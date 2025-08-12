using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace uapabackend.Entidades
{
    [Table("PFT_TTIPO_DOMINIO")]
    public class TtipoDominio
    {
        [Key]
        [Column("TIDO_CODIGO")]
        public int TIDO_CODIGO { get; set; }

        [Column("TIDO_NOMBRE")]
        [MaxLength(100)]
        public string TIDO_NOMBRE { get; set; }

        [Column("TIDO_DESCRIPCION")]
        [MaxLength(200)]
        public string TIDO_DESCRIPCION { get; set; }

        [Column("TIDO_ESTADO")]
        public bool TIDO_ESTADO { get; set; }

        public ICollection<Tdominio> Dominios { get; set; }
    }
}
