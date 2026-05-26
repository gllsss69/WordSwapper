namespace WordSwapper
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }


        private void button1_Click(object sender, EventArgs e)
        {
            string inputText = textBoxInput.Text.Trim();

            if (string.IsNullOrEmpty(inputText))
            {
                labelResult.Text = "Будь ласка, введіть текст.";
                return;
            }

            string[] words = inputText.Split(new char[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);

            if (words.Length > 1)
            {
                string temp = words[0];
                words[0] = words[words.Length - 1];
                words[words.Length - 1] = temp;
            }

            string resultText = string.Join(" ", words);

            labelResult.Text = resultText;
        }

    }
}
