using OpenQA.Selenium;
using System;
using System.Collections.Generic;
using System.Text;

namespace SauceDemoUiTestAutomation.Pages
{
    internal class LoginPage
    {
        private By _username = By.Id("id=\"user-name\"");
        private By _password = By.Id("id=\"password\"");
        private By _LoginButton = By.XPath("//input[@name=\"login-button\"]");
        private By _Requiredusernamemsg = By.XPath("//input[@name=\"login-button\"]");
        private By _RequiredPasswordmsg = By.XPath("//input[@name=\"login-button\"]");
        private By _RequiredUsernameandPasswordMismatch = By.XPath("//input[@name=\"login-button\"]");


        public void Enterusername(String username) { 
        
        }
        public void ClearUsername()
        {

        }
        public void getUsername() { 
        
        }
        public void EnterPassword(String password)
        {

        }
        public void ClearPassword()
        {

        }
        public void clickLogin() { 
        
        }
        public void click(String username, String password) {

            Enterusername(username);
            EnterPassword(password);
            clickLogin();

        }
        public void isusernamefieldShown()
        {


        }
        public void ispasswordfieldShown()
        {


        }
        public void isloginButtonShown() { 
        
        }
        public void usernameRequiredErrorShown()
        {


        }
        public void getusernameRequiredErrorMessage()
        {


        }

        public void passwordRequiredErrorShown()
        {


        }
        public void getpasswordRequiredErrormessage()
        {


        }
        public void usernameandpasswordmismatchErrorShown() { 
        
        }

    }
}
