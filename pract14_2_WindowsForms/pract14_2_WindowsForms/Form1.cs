using System.Text;
using System.Text.RegularExpressions;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace pract14_2_WindowsForms
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        static public string CheckInput(string input)
        {
            char[] chars = { '-', '+', '=', ':', '/', '^', '*', '!', ' ', ')', '(' };
            string result = "";
            foreach (char s in input)
            {
                if (char.IsDigit(s) || chars.Contains(s))
                {
                    result += s;
                }
            }
            return result;
        }
        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            int cursorPosition = textBox1.SelectionStart;
            int oldLength = textBox1.Text.Length;
            string newLine = CheckInput(textBox1.Text);
            if (newLine != textBox1.Text)
            {
                textBox1.Text = newLine;
                int newCursorPosition = cursorPosition - (oldLength - newLine.Length);
                if (newCursorPosition < 0)
                {
                    textBox1.SelectionStart = 0;
                }
                else
                {
                    textBox1.SelectionStart = newCursorPosition;
                }
            }
        }
        static public string CheckMathExample(string examble, out string error)
        {
            error = "";
            StringBuilder result = new StringBuilder();
            Stack<int> indexChar = new Stack<int>();
            for(int i = 0; i < examble.Length; i++)
            {
                if (examble[i] == '(')
                {
                    indexChar.Push(result.Length);
                    result.Append(examble[i]);
                }
                else if (examble[i] == ')')
                {
                    if (indexChar.Count > 0)
                    {
                        indexChar.Pop();
                        result.Append(examble[i]);
                    }
                    else
                    {
                        error += $"Удаленна лишняя ')' на позиции: {i}\n";
                    }
                }
                else
                {
                    result.Append(examble[i]);
                }
            }
            while (indexChar.Count > 0)
            {
                int pos = indexChar.Pop();
                result.Append(')');
                error += $"Добавлена недостающая ')' для '(' на позиции: {pos}\n";
            }
            string final = result.ToString();
            final = Regex.Replace(final, @"(\(\s*\d+[\.,]?\d*\s*[+\-*/^]\s*)\)\s*[+\-*/^]?\s*(\d+[\.,]?\d*)", "$1 $2)");
            final = Regex.Replace(final, @"([+\-*/^])\)", ")");
            final = Regex.Replace(final, @"\(\s*\)", "");
            while (Regex.IsMatch(final, @"\(\s*(\d+[\.,]?\d*)\s*\)"))
            {
                final = Regex.Replace(final, @"\(\s*(\d+[\.,]?\d*)\s*\)", "$1");
            }
            return final;
        }
        private void button1_Click(object sender, EventArgs e)
        {
            label2.Text = "";
            string newExample = CheckMathExample(textBox1.Text, out string error);
            textBox1.Text = newExample;
            if (error != "")
            {
                label2.Text = "Исправление выражения:\n" +error;
            }
            File.WriteAllText("t.txt", newExample);
            MessageBox.Show("Математическое выражение записано в файл!", "Выполнено", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}
