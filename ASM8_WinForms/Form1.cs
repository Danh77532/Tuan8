using System.Text;
using System.Text.Json;

namespace ASM8_WinForms
{
    public partial class Form1 : Form
    {
        private readonly string BaseUrl = "http://localhost:9999";

        public Form1()
        {
            InitializeComponent();
        }

        private async Task<List<Book>> GetBooksAsync(string apiUrl)
        {
            using var client = new HttpClient();
            var response = await client.GetAsync(apiUrl);

            if (!response.IsSuccessStatusCode)
            {
                throw new Exception($"Failed to get books: {response.StatusCode}");
            }

            var json = await response.Content.ReadAsStringAsync();
            return JsonSerializer.Deserialize<List<Book>>(json, new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            }) ?? new List<Book>();
        }

        private async Task<bool> AddBookAsync(Book book)
        {
            using var client = new HttpClient();
            var json = JsonSerializer.Serialize(book);
            var content = new StringContent(json, Encoding.UTF8, "application/json");
            var response = await client.PostAsync(BaseUrl + "/api/BookAPI/Add", content);
            return response.IsSuccessStatusCode;
        }

        private async void btnSearch_Click(object sender, EventArgs e)
        {
            try
            {
                var keySearch = txtSearch.Text.Trim();
                var apiUrl = BaseUrl + "/api/BookAPI/Search?keySearch=" + Uri.EscapeDataString(keySearch);
                var books = await GetBooksAsync(apiUrl);

                dgvBooks.DataSource = null;
                dgvBooks.DataSource = books;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Loi tim kiem: " + ex.Message);
            }
        }

        private async void btnAdd_Click(object sender, EventArgs e)
        {
            try
            {
                var book = new Book
                {
                    Title = txtTitle.Text.Trim(),
                    Author = txtAuthor.Text.Trim(),
                    Price = decimal.Parse(txtPrice.Text.Trim()),
                    Quantity = int.Parse(txtQuantity.Text.Trim()),
                    Image = txtImage.Text.Trim(),
                    Description = txtDescription.Text.Trim(),
                    CategoryId = int.Parse(txtCategoryId.Text.Trim())
                };

                var result = await AddBookAsync(book);
                if (result)
                {
                    MessageBox.Show("Them sach thanh cong");
                    ClearInput();
                    await ReloadBooksAsync();
                }
                else
                {
                    MessageBox.Show("Them sach that bai");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Loi them sach: " + ex.Message);
            }
        }

        private async Task ReloadBooksAsync()
        {
            var books = await GetBooksAsync(BaseUrl + "/api/BookAPI/Search");
            dgvBooks.DataSource = null;
            dgvBooks.DataSource = books;
        }

        private void ClearInput()
        {
            txtTitle.Clear();
            txtAuthor.Clear();
            txtPrice.Clear();
            txtQuantity.Clear();
            txtImage.Clear();
            txtDescription.Clear();
            txtCategoryId.Clear();
        }

        private void txtTitle_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
