
namespace Employee.Entities
{
    class CommonEmployee
    {
        public string name { get; private set; }
        public int hours { get; private set; }
        public double valuePerHour { get; private set; }

        public CommonEmployee(string name, int hours, double valuePerHour)
        {
            this.name = name;
            this.hours = hours;
            this.valuePerHour = valuePerHour;
        }

        public virtual double Payment () // permite sobrescrita (override) por classes derivadas (herdeiras).
        {
            return hours * valuePerHour;
        }
    }
}
