namespace DesafioMinimalAPI.Data
{
    // Esta é a nossa classe "Modelo"
    public class Tarefa
    {
        public int Id { get; set; }
        public string Nome { get; set; } = string.Empty;
        public bool EstaCompleta { get; set; }
    }
}