using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Net.Http.Json;
using System.Windows.Forms;

namespace RequestApp.UI
{

    public partial class Form1 : Form
    {
        private readonly HttpClient _httpClient = new HttpClient(
            new HttpClientHandler
            {
                ServerCertificateCustomValidationCallback =
                    HttpClientHandler.DangerousAcceptAnyServerCertificateValidator
            })
        {
            BaseAddress = new Uri("https://localhost:7293/")
        };

        public Form1()
        {
            InitializeComponent();
        }

        private async Task LoadRequestsAsync()
        {
            try
            {
                var requests = await _httpClient.GetFromJsonAsync<List<UserRequest>>("requests");
                dataGridView1.DataSource = requests;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка загрузки: " + ex.Message);
            }
        }

        private async void loadButton_Click(object sender, EventArgs e)
        {
            await LoadRequestsAsync();
        }

        private async void addButton_Click(object sender, EventArgs e)
        {
            var request = new UserRequest
            {
                Title = titleTextBox.Text,
                AuthorName = authorTextBox.Text,
                Description = descriptionTextBox.Text,
                Priority = "Normal",
                Status = "New",
            };
            await _httpClient.PostAsJsonAsync("requests", request);
            titleTextBox.Clear();
            authorTextBox.Clear();
            descriptionTextBox.Clear();
            await LoadRequestsAsync();
        }

        private async void updateButton_Click(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow == null)
            {
                MessageBox.Show("Выберите строку в таблице!");
                return;
            }
            var id = (Guid)dataGridView1.CurrentRow.Cells["Id"].Value;
            var request = new UserRequest
            {
                Id = id,
                Title = titleTextBox.Text,
                AuthorName = authorTextBox.Text,
                Description = descriptionTextBox.Text,
                Priority = "Normal",
                Status = dataGridView1.CurrentRow.Cells["Status"].Value?.ToString() ?? "New",
            };
            await _httpClient.PutAsJsonAsync($"requests/{id}", request);

            await LoadRequestsAsync();
        }

        private async void deleteButton_Click(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow == null)
            {
                MessageBox.Show("Выберите строку в таблице!");
                return;
            }
            var id = (Guid)dataGridView1.CurrentRow.Cells["Id"].Value;
            await _httpClient.DeleteAsync($"requests/{id}");
            await LoadRequestsAsync();
        }

        private async void changeStatusButton_Click(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow == null)
            {
                MessageBox.Show("Выберите строку в таблице!");
                return;
            }

            var idCell = dataGridView1.CurrentRow.Cells["Id"].Value;
            if (idCell == null || !Guid.TryParse(idCell.ToString(), out var id) || id == Guid.Empty)
            {
                MessageBox.Show("Выберите существующую заявку, а не пустую строку!");
                return;
            }

            if (statusComboBox.SelectedItem == null)
            {
                MessageBox.Show("Выберите статус в списке!");
                return;
            }

            var statusText = statusComboBox.SelectedItem.ToString();
            var response = await _httpClient.PutAsync(
                $"requests/{id}/status?status={statusText}", null);

            if (!response.IsSuccessStatusCode)
            {
                var body = await response.Content.ReadAsStringAsync();
                MessageBox.Show($"Сервер вернул ошибку: {(int)response.StatusCode} {response.StatusCode}\n{body}");
                return;
            }

            await LoadRequestsAsync();
        }
        private async void Form1_Load(object sender, EventArgs e)
        {
            await LoadRequestsAsync();
        }
        private void label1_Click(object sender, EventArgs e)
        {
        }
        public class UserRequest
        {
            public Guid Id { get; set; }
            public string Title { get; set; } = "";
            public string AuthorName { get; set; } = "";
            public string Description { get; set; } = "";
            public string Priority { get; set; } = "Normal";
            public string Status { get; set; } = "New";
        }
    }
}