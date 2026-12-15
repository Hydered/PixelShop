using System.Globalization;
using System.IO;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using Microsoft.Win32;
using PixelShop.Models;
using PixelShop.Services;

namespace PixelShop.Views
{
    public partial class ProductEditorWindow : Window
    {
        private static readonly CultureInfo RussianCulture = CultureInfo.GetCultureInfo("ru-RU");
        private readonly ProductDetails? _originalProduct;
        private BitmapSource? _selectedPhoto;

        public ProductEditorWindow(int? productId)
        {
            if (Session.IsGuest || !string.Equals(
                Session.RoleName,
                "Администратор",
                StringComparison.OrdinalIgnoreCase))
            {
                throw new InvalidOperationException("Редактировать товары может только администратор.");
            }

            InitializeComponent();
            ProductEditorOptions options = PixelRepository.LoadProductEditorOptions();
            CategoryComboBox.ItemsSource = options.Categories;
            ManufacturerComboBox.ItemsSource = options.Manufacturers;
            SupplierComboBox.ItemsSource = options.Suppliers;
            UnitComboBox.ItemsSource = options.Units;
            PhotoPreview.Source = ProductCardFactory.LoadPhoto(null);

            if (productId.HasValue)
            {
                _originalProduct = PixelRepository.LoadProductDetails(productId.Value)
                    ?? throw new InvalidOperationException("Товар не найден. Обновите список товаров.");
                Title = "Редактирование товара";
                HeaderTextBlock.Text = "Редактирование товара";
                ProductIdPanel.Visibility = Visibility.Visible;
                ProductIdTextBox.Text = _originalProduct.ProductId.ToString(RussianCulture);
                ArticleTextBox.Text = _originalProduct.Article;
                ArticleTextBox.IsReadOnly = true;
                ProductNameTextBox.Text = _originalProduct.ProductName;
                CategoryComboBox.SelectedItem = _originalProduct.CategoryName;
                DescriptionTextBox.Text = _originalProduct.Description;
                ManufacturerComboBox.SelectedItem = _originalProduct.ManufacturerName;
                SupplierComboBox.SelectedItem = _originalProduct.SupplierName;
                PriceTextBox.Text = _originalProduct.Price.ToString("0.00", RussianCulture);
                UnitComboBox.SelectedItem = _originalProduct.UnitName;
                StockTextBox.Text = _originalProduct.StockQuantity.ToString(RussianCulture);
                DiscountTextBox.Text = _originalProduct.DiscountPercent.ToString("0.##", RussianCulture);
                PhotoStatusTextBlock.Text = string.IsNullOrWhiteSpace(_originalProduct.PhotoPath)
                    ? "Фото не задано"
                    : "Текущее фото: " + _originalProduct.PhotoPath;
                PhotoPreview.Source = ProductCardFactory.LoadPhoto(_originalProduct.PhotoPath);
            }
            else
            {
                Title = "Добавление товара";
                HeaderTextBlock.Text = "Добавление товара";
            }
        }

        private void ChoosePhotoButton_Click(object sender, RoutedEventArgs e)
        {
            OpenFileDialog dialog = new OpenFileDialog
            {
                Title = "Выберите фото товара",
                Filter = "Файлы изображений|*.png;*.jpg;*.jpeg;*.bmp;*.gif",
                CheckFileExists = true,
                Multiselect = false,
            };

            if (dialog.ShowDialog(this) != true)
            {
                return;
            }

            try
            {
                BitmapDecoder decoder = BitmapDecoder.Create(
                    new Uri(dialog.FileName, UriKind.Absolute),
                    BitmapCreateOptions.PreservePixelFormat,
                    BitmapCacheOption.OnLoad);
                if (decoder.Frames.Count == 0)
                {
                    throw new InvalidDataException("Выбранный файл не содержит изображения.");
                }

                _selectedPhoto = decoder.Frames[0];
                _selectedPhoto.Freeze();
                PhotoPreview.Source = _selectedPhoto;
                PhotoStatusTextBlock.Text = Path.GetFileName(dialog.FileName);
            }
            catch (Exception exception)
            {
                MessageBox.Show(
                    "Не удалось открыть выбранное фото. " + exception.Message,
                    "Фото товара",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
            }
        }

        private void SaveButton_Click(object sender, RoutedEventArgs e)
        {
            if (!EnsureAdministrator()
                || !TryReadProduct(out ProductDetails? product)
                || product == null)
            {
                return;
            }

            string? newPhotoPath = null;
            try
            {
                string? photoPath = _originalProduct?.PhotoPath;
                if (_selectedPhoto != null)
                {
                    newPhotoPath = SavePhoto(_selectedPhoto);
                    photoPath = newPhotoPath;
                }

                ProductDetails savedProduct = new ProductDetails
                {
                    ProductId = product.ProductId,
                    Article = product.Article,
                    ProductName = product.ProductName,
                    CategoryName = product.CategoryName,
                    Description = product.Description,
                    ManufacturerName = product.ManufacturerName,
                    SupplierName = product.SupplierName,
                    Price = product.Price,
                    UnitName = product.UnitName,
                    StockQuantity = product.StockQuantity,
                    DiscountPercent = product.DiscountPercent,
                    PhotoPath = photoPath,
                };

                if (_originalProduct == null)
                {
                    PixelRepository.AddProduct(savedProduct);
                }
                else
                {
                    PixelRepository.UpdateProduct(savedProduct);
                }
            }
            catch (Exception exception)
            {
                string message = exception.Message;
                if (newPhotoPath != null)
                {
                    try
                    {
                        DeletePhotoFile(newPhotoPath);
                    }
                    catch (Exception cleanupException)
                    {
                        message += Environment.NewLine
                            + "Не удалось удалить временный файл фото: "
                            + cleanupException.Message;
                    }
                }

                MessageBox.Show(
                    message,
                    "Сохранение товара",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
                return;
            }

            if (newPhotoPath != null && _originalProduct?.PhotoPath is string oldPhotoPath)
            {
                try
                {
                    DeleteReplacedPhoto(oldPhotoPath);
                }
                catch (Exception exception)
                {
                    MessageBox.Show(
                        "Товар сохранен, но прежнее фото не удалось удалить. " + exception.Message,
                        "Сохранение товара",
                        MessageBoxButton.OK,
                        MessageBoxImage.Warning);
                }
            }

            MessageBox.Show(
                _originalProduct == null ? "Товар добавлен." : "Изменения сохранены.",
                "Карточка товара",
                MessageBoxButton.OK,
                MessageBoxImage.Information);
            DialogResult = true;
        }

        private bool TryReadProduct(out ProductDetails? product)
        {
            product = null;
            string article = ArticleTextBox.Text.Trim();
            string productName = ProductNameTextBox.Text.Trim();
            string description = DescriptionTextBox.Text.Trim();
            if (_originalProduct == null && article.Length == 0)
            {
                return ShowValidationError("Укажите артикул товара.");
            }

            if (article.Length > 20 || productName.Length == 0 || productName.Length > 200)
            {
                return ShowValidationError("Укажите наименование товара длиной не более 200 символов.");
            }

            if (description.Length > 500)
            {
                return ShowValidationError("Описание не должно превышать 500 символов.");
            }

            if (CategoryComboBox.SelectedItem is not string categoryName
                || ManufacturerComboBox.SelectedItem is not string manufacturerName
                || SupplierComboBox.SelectedItem is not string supplierName
                || UnitComboBox.SelectedItem is not string unitName)
            {
                return ShowValidationError("Выберите категорию, производителя, поставщика и единицу измерения.");
            }

            if (!TryParseDecimal(PriceTextBox.Text, out decimal price)
                || price < 0m
                || price > 99999999.99m
                || decimal.Round(price, 2) != price)
            {
                return ShowValidationError("Цена должна быть неотрицательной и содержать не более двух знаков после запятой.");
            }

            if (!int.TryParse(StockTextBox.Text.Trim(), NumberStyles.None, RussianCulture, out int stockQuantity)
                || stockQuantity < 0)
            {
                return ShowValidationError("Количество на складе должно быть целым неотрицательным числом.");
            }

            if (!TryParseDecimal(DiscountTextBox.Text, out decimal discountPercent)
                || discountPercent < 0m
                || discountPercent > 100m
                || decimal.Round(discountPercent, 2) != discountPercent)
            {
                return ShowValidationError("Скидка должна быть от 0 до 100% с точностью до сотых.");
            }

            product = new ProductDetails
            {
                ProductId = _originalProduct?.ProductId ?? 0,
                Article = _originalProduct?.Article ?? article,
                ProductName = productName,
                CategoryName = categoryName,
                Description = description,
                ManufacturerName = manufacturerName,
                SupplierName = supplierName,
                Price = price,
                UnitName = unitName,
                StockQuantity = stockQuantity,
                DiscountPercent = discountPercent,
                PhotoPath = _originalProduct?.PhotoPath,
            };
            return true;
        }

        private static bool TryParseDecimal(string text, out decimal value)
        {
            string normalized = text.Trim().Replace(" ", string.Empty).Replace(',', '.');
            return decimal.TryParse(
                normalized,
                NumberStyles.AllowDecimalPoint,
                CultureInfo.InvariantCulture,
                out value);
        }

        private bool ShowValidationError(string message)
        {
            MessageBox.Show(
                message,
                "Проверьте данные товара",
                MessageBoxButton.OK,
                MessageBoxImage.Warning);
            return false;
        }

        private bool EnsureAdministrator()
        {
            if (!Session.IsGuest && string.Equals(
                Session.RoleName,
                "Администратор",
                StringComparison.OrdinalIgnoreCase))
            {
                return true;
            }

            MessageBox.Show(
                "Добавлять и редактировать товары может только администратор.",
                "Действие запрещено",
                MessageBoxButton.OK,
                MessageBoxImage.Warning);
            return false;
        }

        private static string SavePhoto(BitmapSource source)
        {
            double scale = Math.Min(1d, Math.Min(300d / source.PixelWidth, 200d / source.PixelHeight));
            BitmapSource output = source;
            if (scale < 1d)
            {
                TransformedBitmap resized = new TransformedBitmap(
                    source,
                    new ScaleTransform(scale, scale));
                resized.Freeze();
                output = resized;
            }

            string fileName = "product-" + Guid.NewGuid().ToString("N") + ".png";
            string imageDirectory = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "images");
            Directory.CreateDirectory(imageDirectory);
            string fullPath = Path.Combine(imageDirectory, fileName);
            try
            {
                PngBitmapEncoder encoder = new PngBitmapEncoder();
                encoder.Frames.Add(BitmapFrame.Create(output));
                using (FileStream stream = File.Create(fullPath))
                {
                    encoder.Save(stream);
                }

                return Path.Combine("images", fileName);
            }
            catch
            {
                if (File.Exists(fullPath))
                {
                    File.Delete(fullPath);
                }

                throw;
            }
        }

        private static void DeleteReplacedPhoto(string photoPath)
        {
            string fileName = Path.GetFileName(photoPath);
            if (string.Equals(fileName, "picture.png", StringComparison.OrdinalIgnoreCase)
                || PixelRepository.IsProductPhotoUsed(photoPath))
            {
                return;
            }

            string normalizedPath = photoPath
                .Replace('/', Path.DirectorySeparatorChar)
                .Replace('\\', Path.DirectorySeparatorChar);
            string imageDirectory = Path.GetFullPath(
                Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "images"));
            string fullPath = Path.GetFullPath(
                Path.Combine(AppDomain.CurrentDomain.BaseDirectory, normalizedPath));
            string imageDirectoryPrefix = imageDirectory + Path.DirectorySeparatorChar;
            if (!fullPath.StartsWith(imageDirectoryPrefix, StringComparison.OrdinalIgnoreCase))
            {
                return;
            }

            if (File.Exists(fullPath))
            {
                File.Delete(fullPath);
            }
        }

        private static void DeletePhotoFile(string photoPath)
        {
            string fullPath = Path.GetFullPath(
                Path.Combine(AppDomain.CurrentDomain.BaseDirectory, photoPath));
            if (File.Exists(fullPath))
            {
                File.Delete(fullPath);
            }
        }

        private void CancelButton_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }
    }
}
