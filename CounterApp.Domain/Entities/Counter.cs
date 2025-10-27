using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CounterApp.Domain.Entities
{

    public class Counter
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public Guid Id { get; set; }
        public int Value { get; set; }

        public void Increment() => Value++;
        public void Decrement() => Value--;
        public void Reset() => Value = 0;

    }
}
