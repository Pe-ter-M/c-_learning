using Abstraction;
using Example;

Person person= new Person(1001,"Peter", "petermburu8526@gmail.com", Gender.Male);
// Console.WriteLine(person);
EmailService emailService= new EmailService();
emailService.send("Hello there");
