using System.Threading.Tasks;

namespace CopyFileData
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }


        private void button6_Click(object sender, EventArgs e)
        {
            cts.Cancel();
            cts = new CancellationTokenSource();
            progressBar1.Value = 0;
            textBox1.Text = "";
            textBox2.Text = "";
        }

        private void button1_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog openFileDialog = new OpenFileDialog())
            {
                openFileDialog.Filter = "Text files (*.txt)|*.txt|All files (*.*)|*.*";
                openFileDialog.InitialDirectory = @"C:\"; 

                if (openFileDialog.ShowDialog() == DialogResult.OK)
                {
                    string filePath = openFileDialog.FileName;
                    MessageBox.Show("Seçilen dosya yolu: " + filePath);
                    textBox1.Text = filePath;
                }
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog openFileDialog = new OpenFileDialog())
            {
                openFileDialog.Filter = "Text files (*.txt)|*.txt|All files (*.*)|*.*";
                openFileDialog.InitialDirectory = @"C:\"; 

                if (openFileDialog.ShowDialog() == DialogResult.OK)
                {
                    string filePath = openFileDialog.FileName;
                    textBox2.Text = filePath;
                }
            }
        }


        CancellationTokenSource cts = new CancellationTokenSource();
        private async void button4_Click_1(object sender, EventArgs e)
        {
            string file1 = textBox1.Text;
            string file2 = textBox2.Text;
            //control
            if (string.IsNullOrWhiteSpace(file1) || string.IsNullOrWhiteSpace(file2))
            {
                MessageBox.Show("Bele bir fayl tapilmadi!!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }


            progressBar1.Value = 0;
            int totalSteps = 100;
            int delayPerStep = 50;
            try
            {
                for (int i = 0; i < totalSteps; i++)
                {
                    cts.Token.ThrowIfCancellationRequested();
                    await Task.Delay(delayPerStep, cts.Token);
                    progressBar1.Value = (i + 1);
                }
                File.Copy(file1, file2, true);
                progressBar1.Value = 0;

                DialogResult resume = MessageBox.Show("data ugurla kopyalandi. \nNotepad ile acilsin?", "Ac", MessageBoxButtons.YesNo, MessageBoxIcon.Information);
                if (resume == DialogResult.No) return;
                else
                    System.Diagnostics.Process.Start("notepad.exe", file2);
            }
            catch (OperationCanceledException)
            {
                MessageBox.Show("Prosses dayandirildi.");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

        }



        private void button3_Click(object sender, EventArgs e)
        {
            cts.Cancel();
            cts = new CancellationTokenSource();
            progressBar1.Value = 0;
        }
    }
}
