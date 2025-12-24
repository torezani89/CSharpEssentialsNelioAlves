
namespace HashSet_Log_Usuarios.Entities
{
    class LogRecord
    {
        public string Username { get; set; }
        public DateTime Instant { get; set; }

        public LogRecord(string username, DateTime instant)
        {
            Username = username;
            Instant = instant;
        }

        public override int GetHashCode()
        // chamado automaticamente em set.Add(new LogRecord(username, instant))
        // determinar o bucket onde o novo obj será armazenado
        // Se encontrar outros obj no msm bucket, chama Equals para verificar se algum deles é igual
        {
            return Username.GetHashCode();
        }

        public override bool Equals(object? obj)
        {
            if (!(obj is LogRecord)) return false;
            LogRecord other = (LogRecord)obj; // downcast
            return Username.Equals(other.Username);
        }
    }
}
