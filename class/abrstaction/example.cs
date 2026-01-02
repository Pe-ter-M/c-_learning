namespace Abstraction
{
    public class EmailService
    {
        private void connect()
        {
            System.Console.WriteLine("Connecting to server");
        }
        private void authencticate()
        {
            System.Console.WriteLine("Authenticating to the server");
        }
        public void send(string message)
        {
            connect();
            authencticate();
            System.Console.WriteLine("Sending mail");
            System.Console.WriteLine(message);
            disconnect();
        }
        private void disconnect()
        {
            System.Console.WriteLine("Disconnecting from server");
        }
    }
}