namespace ChamaBoy.Models
{
    public class MunicipioIbge
    {
        public int Id { get; set; }
        public string Nome { get; set; }
        public Microrregiao Microrregiao { get; set; }
    }

    public class Microrregiao
    {
        public Mesorregiao Mesorregiao { get; set; }
    }

    public class Mesorregiao
    {
        public Uf Uf { get; set; }
    }

    public class Uf
    {
        public string Sigla { get; set; }
    }
}
