using System.ComponentModel.DataAnnotations;

namespace Clients.Model
{
    public class Order
    {
        public int Id { get; set; }

        public DateTime Date { get; set; }
        public Client Client { get; set; }
        public string? Note {  get; set; }


        public Order() { }

        public Order(int id, DateTime date, Client client, string note)
        {
            Id = id;
            Date = date;
            Client = client;
            Note = note;
        }


    }
}
