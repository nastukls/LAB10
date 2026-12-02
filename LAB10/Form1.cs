namespace LAB10
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();

            comboBoxEvent.Items.Add("Конференция");
            comboBoxEvent.Items.Add("Мастер-класс");
            comboBoxEvent.Items.Add("Семинар");
            comboBoxEvent.Items.Add("Выставка");
        }

        private void buttonSubmit_Click(object sender, EventArgs e)
        {
            if (textBoxName.Text == "")
            {
                labelResult.Text = "Введите имя участника";
                return;
            }

            int age;

            if (!int.TryParse(textBoxAge.Text, out age) || age <= 0 || age > 120)
            {
                labelResult.Text = "Введите корректный возраст";
                return;
            }

            if (comboBoxEvent.SelectedItem == null)
            {
                labelResult.Text = "Выберите мероприятие";
                return;
            }

            if (!radioButtonOffline.Checked && !radioButtonOnline.Checked)
            {
                labelResult.Text = "Выберите формат участия";
                return;
            }

            string name = textBoxName.Text;
            string eventName = comboBoxEvent.SelectedItem.ToString();

            string format;

            if (radioButtonOffline.Checked)
            {
                format = "Очно";
            }
            else
            {
                format = "Онлайн";
            }

            string notifications;

            if (checkBoxNotifications.Checked)
            {
                notifications = "Да";
            }
            else
            {
                notifications = "Нет";
            }

            labelResult.Text =
                "Анкета участника:" +
                " Имя: " + name +
                " Возраст: " + age +
                "\nМероприятие: " + eventName +
                " Формат участия: " + format +
                "\nУведомления: " + notifications;
        }

        private void buttonClear_Click(object sender, EventArgs e)
        {
            textBoxName.Clear();
            textBoxAge.Clear();

            comboBoxEvent.SelectedIndex = -1;

            radioButtonOffline.Checked = false;
            radioButtonOnline.Checked = false;

            checkBoxNotifications.Checked = false;

            labelResult.Text = "";
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }
    }
}
