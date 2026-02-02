using System.Xml.XPath;

namespace _1._1_GUI_Front_End
{
    public partial class Form1 : Form
    {
        private enum CalcOperators
        {
            Add,
            Subtract,
            Multiply,
            Divide
        }

        // 4 pillars of programming - variables, functions/methods/modules, decision logic (if/else), loops

        // Seconds being counted/saved at the start of load
        private int secondsElapsed = 0;

        public Form1()
        {
            // this will fire the method that builds the GUI elements (4mCalc.Designer.cs)
            InitializeComponent();
        }

        // This will allow anything to start running when the form loads
        // Start the CowTimer on load
        private void Form1_Load(object sender, EventArgs e)
        {
            CowTimer.Start();
        }

        // Function used to count the seconds on the CowTimer
        private void timer1_Tick(object sender, EventArgs e)
        {
            secondsElapsed++;
            lblTimer.Text = secondsElapsed.ToString("D6");
        }

        // Display MOOOOO!! on MooButton click6
        private void MooButton_Click(object sender, EventArgs e)
        {
            lblResult.Text = "MOOOOO!!";
        }

        // accessor value - private - this function/method can only be used in the current class (file)
        // the next value is return type - if no value is going to be returned, use void

        // event handler for adding numbers
        private void BTadd_Click(object sender, EventArgs e)
        {
            // single line comment
            /* multi line comment */

            // call validate input so that the user's input can be checked and converted to doubles
            if (ValidateInput(out double number1, out double number2))
            {
                // call the calculate function - pass the numbers in
                Calculate(number1, number2, CalcOperators.Add);
            }

        }

        // event handler for subtracting numbers
        private void BTsub_Click_1(object sender, EventArgs e)
        {
            // call validate input so that the user's input can be checked and converted to doubles
            if (ValidateInput(out double number1, out double number2))
            {
                // call the calculate function - pass the numbers in
                Calculate(number1, number2, CalcOperators.Subtract);
            }

        }

        // event handler for multiplying numbers
        private void BTmult_Click(object sender, EventArgs e)
        {
            // call validate input so that the user's input can be checked and converted to doubles
            if (ValidateInput(out double number1, out double number2))
            {
                // call the calculate function - pass the numbers in
                Calculate(number1, number2, CalcOperators.Multiply);
            }
        }

        // event handler for dividing numbers
        private void BTdiv_Click(object sender, EventArgs e)
        {
            // call validate input so that the user's input can be checked and converted to doubles
            if (ValidateInput(out double number1, out double number2))
            {
                // call the calculate function - pass the numbers in
                Calculate(number1, number2, CalcOperators.Divide);
            }
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }
        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }
        private void label1_Click(object sender, EventArgs e)
        {

        }
        private void label1_Click_1(object sender, EventArgs e)
        {

        }
        private void txtBox1_TextChanged(object sender, EventArgs e)
        {

        }
        private void lblMath_Click(object sender, EventArgs e)
        {

        }

        // function to do all of the calculations 
        private void Calculate(double number1, double number2, CalcOperators operation)
        {
            ShowMessage("");
            ShowResult("");


            // variable to hold the result of the calculation
            double result = 0;

            // decision logic that will vary based on the type of operation
            // we could use if/else logic or switch
            switch (operation)
            {
                // if the value of the operation is Add
                case CalcOperators.Add:
                    // add the numbers together
                    result = number1 + number2;
                    // break will stop the switch statement from running
                    break;
                // if the value of the operation is Subtract
                case CalcOperators.Subtract:
                    // subtract the numbers
                    result = number1 - number2;
                    break;
                // if the value of the operation is multiply
                case CalcOperators.Multiply:
                    result = number1 * number2;
                    break;
                // if the value of the operation is divide
                case CalcOperators.Divide:
                    if (number1 == 0)
                    {
                        ShowMessage("Cannot divide by 0.");
                    }
                    else
                    {
                        result = number1 / number2;
                    }
                    break;

                // our default case - if the operation was not in the list of options, that case will run
                default:
                    ShowMessage("Invalid operation. Please try again.");
                    break;
            }

            // send the results to the method to show the result
            ShowResult($"Result: {result}");
        }

        // function to show the user message(s)
        private void ShowMessage(string message)
        {
            lblMessage.Text = message;
        }

        // function to show the result
        private void ShowResult(string result)
        {
            lblMath.Text = result;
        }


        // function to sanitize the user input - convert the string values to doubles
        // We cna use the out keyword so that we can effectively pass back multiple values from our function
        // this function will pass back true/false and num1 and num2
        private bool ValidateInput(out double num1, out double num2)
        {
            // give the output parameters default values
            num1 = 0;
            num2 = 0;

            // lets check and see if the user entered in numbers in the textboxes
            if (double.TryParse(txtBox1.Text, out num1) && double.TryParse(txtBox2.Text, out num2))
            {
                return true;
            }
            else
            {
                ShowMessage("Please only enter numbers.");
                return false;
            }

            /* Negative version thats used more often
            
            if (!double.TryParse(txtBox1.Text, out num1) || !double.TryParse(txtBox2.Text, out num2))
            {
                ShowMessage("Please only enter numbers.");
                return false;
            }
                return true;
            */
        }

        // function for cow hunger text box
        private void txtHungry_TextChanged(object sender, EventArgs e)
        {
            int hoursSinceFed;

            // safely try to parse the text
            bool success = int.TryParse(txtHungry.Text, out hoursSinceFed);

            if (success)
            {
                // call our boolean function
                // print our the resulting response in text if it failed or succeded 
                bool hungry = CowHunger(hoursSinceFed);

                if (hungry)
                {
                    lblHungryResult.Text = "The Cow is Hungry!";
                }
                else
                {
                    lblHungryResult.Text = "The Cow isn't Hungry!";
                }
            }
            else
            {
                // handle empty or invalid input
                lblHungryResult.Text = "Please enter a valid number!";
            }
        }

        // function to hold cow hunger boolean 
        private bool CowHunger(int hoursSinceFed)
        {
            return hoursSinceFed > 6;
        }

        // function to see how many cows there are
        private void txtCowNum_TextChanged(object sender, EventArgs e)
        {
            int cowNumber;

            // safely try to parse the text
            // print our the resulting response in text if it failed or succeded 
            bool success = int.TryParse(txtCowNum.Text, out cowNumber);
            if (success)
            {
                bool exactCow = CowCount(cowNumber);

                if (exactCow)
                {
                    lblCowNumResult.Text = "Thats right! Only 1 Cow!";
                }
                else
                {
                    lblCowNumResult.Text = "Try counting again!";
                }
            }
            else
            {
                lblCowNumResult.Text = "Please enter a valid number!";
            }

        }
        // function to hold the cow number boolean
        private bool CowCount(int cowNumber)
        {
            return cowNumber == 1;
        }

        // function to ask about cows weight and respond 
        private void txtWeight_TextChanged_1(object sender, EventArgs e)
        {
            double cowWeight;

            // Try to safely parse the user input
            bool success = double.TryParse(txtWeight.Text, out cowWeight);

            if (success)
            {
                // Call the non-void function
                double feedAmount = CalculateFeed(cowWeight);

                // Display the result
                lblFeedResult.Text = $"Cow needs {feedAmount:F2} lbs of feed";
            }
            else
            {
                lblFeedResult.Text = ""; // or "Enter a valid weight"
            }
        }

        // function to calculate the feed amount for the cow depending on its weight
        private double CalculateFeed(double cowWeight)
        {
            // Cow eats 2.5% of its weight in feed per day
            return cowWeight * 0.025;
        }

        private void lblWeightAsk_Click(object sender, EventArgs e)
        {

        }

    }
}
