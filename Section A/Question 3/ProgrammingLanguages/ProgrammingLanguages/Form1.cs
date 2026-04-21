namespace ProgrammingLanguages
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            string UserInput = txtLanguage.Text;

            //Prevent empty input
            if (string.IsNullOrEmpty(UserInput))
            {
                lblMessage.Text = "Please enter a language.";
                return;
            }

            //Prevent duplicates
            if (lboxPrograms.Items.Contains(UserInput)) 
            {
                lblMessage.Text = $"'{UserInput}' is already in the list.";
                return;
            }

            //Add to List
            lboxPrograms.Items.Add(UserInput);
            lblMessage.Text = $"Added '{UserInput}' at {DateTime.Now:dd MMM yyyy HH:mm:ss}";
            txtLanguage.Clear();
        }

        private void btnRemove_Click(object sender, EventArgs e)
        {
            if(lboxPrograms.SelectedItem == null)
            {
                lblMessage.Text = "Please select a language to remove.";
                return;
            }

            string removedItem = lboxPrograms.SelectedItem.ToString();
            lboxPrograms.Items.Remove(removedItem);

            lblMessage.Text = $"Removed '{removedItem}' at {DateTime.Now:dd MMM yyyy HH:mm:ss}";
        }

        private void txtLanguage_TextChanged(object sender, EventArgs e)
        {

        }

        private void lboxPrograms_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void lblMessage_Click(object sender, EventArgs e)
        {
            //"Removed" + Userinput + " at " + DateTime.Now.ToString("dd MMM yyy HH:mm:ss");
        }
    }
}
