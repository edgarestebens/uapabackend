using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace uapabackend.Entidades
{
    [Table("PFT_TLUGAR")]
    public class Tlugar
    {
        [Key]
        [Column("LUGA_CODIGO")]
        public required string LUGA_CODIGO { get; set; }

        [Column("LUGA_CODIGO_LISTA")]
        public int LUGA_CODIGO_LISTA { get; set; }

        [Column("LUGA_CODIGO_LUGAR")]
        public required string LUGA_CODIGO_LUGAR { get; set; }

        [Column("LUGA_DESCRIPCION")]
        [MaxLength(200)]
        public string? LUGA_DESCRIPCION { get; set; }

        [Column("LUGA_TIPO_LUGAR")]
        public int LUGA_TIPO_LUGAR { get; set; }

        [Column("LUGA_DEPENDE")]
        public string? LUGA_DEPENDE { get; set; }

        [Column("LUGA_ESTADO")]
        public bool LUGA_ESTADO { get; set; }

        public Tdominio Dominio { get; set; }
        public Tlugar LugarPadre { get; set; }
        public ICollection<Tlugar> LugaresHijos { get; set; }
    }
}
