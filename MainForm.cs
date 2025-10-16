using System.Numerics;

namespace RSA
{
    public partial class MainForm : Form
    {
        private RSAEncryption rsa;

        public MainForm()
        {
            InitializeComponent();
            rsa = new RSAEncryption();
            UpdateKeyInfo();
        }

        private void GenerateKeysBtn_Click(object sender, EventArgs e)
        {
            try
            {
                int keySize = 512;
                if (keySizeCombo.SelectedItem != null)
                {
                    keySize = int.Parse(keySizeCombo.SelectedItem.ToString());
                }

                Cursor = Cursors.WaitCursor;
                UpdateStatus("Генерация ключей...");

                rsa.GenerateKeys(keySize);
                UpdateKeyInfo();

                UpdateStatus("Ключи успешно сгенерированы");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при генерации ключей: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                UpdateStatus("Ошибка при генерации ключей");
            }
            finally
            {
                Cursor = Cursors.Default;
            }
        }

        private void EncryptBtn_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrEmpty(inputTextBox.Text))
                {
                    MessageBox.Show("Введите текст для шифрования", "Предупреждение",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (rsa.PublicKey == BigInteger.Zero || rsa.Modulus == BigInteger.Zero)
                {
                    MessageBox.Show("Сначала сгенерируйте ключи", "Предупреждение",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                UpdateStatus("Шифрование...");

                byte[] encryptedData = rsa.EncryptString(inputTextBox.Text, rsa.PublicKey, rsa.Modulus);
                string base64Encrypted = Convert.ToBase64String(encryptedData);

                encryptedTextBox.Text = base64Encrypted;
                UpdateStatus("Текст успешно зашифрован");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при шифровании: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                UpdateStatus("Ошибка при шифровании");
            }
        }

        private void DecryptBtn_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrEmpty(encryptedInputBox.Text))
                {
                    MessageBox.Show("Введите данные для дешифрования", "Предупреждение",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (rsa.PrivateKey == BigInteger.Zero)
                {
                    MessageBox.Show("Приватный ключ не установлен", "Ошибка",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                UpdateStatus("Дешифрование...");

                byte[] encryptedData = Convert.FromBase64String(encryptedInputBox.Text);
                string decryptedText = rsa.DecryptString(encryptedData);

                decryptedTextBox.Text = decryptedText;
                UpdateStatus("Текст успешно расшифрован");
            }
            catch (FormatException)
            {
                MessageBox.Show("Неверный формат Base64 строки", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                UpdateStatus("Ошибка формата данных");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при дешифровании: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                UpdateStatus("Ошибка при дешифровании");
            }
        }

        private void UpdateKeyInfo()
        {
            publicKeyBox.Text = rsa.PublicKey.ToString();
            privateKeyBox.Text = rsa.PrivateKey.ToString();
        }

        private void UpdateStatus(string message)
        {
            statusLabel.Text = message;
        }
    }
}