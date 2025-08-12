using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace uapabackend.Entidades
{
    [Table("PFT_TDOMINIO")]
    public class Tdominio
    {
        [Key]
        [Column("DOMI_CODIGO")]
        public int DOMI_CODIGO { get; set; }

        [Column("DOMI_CODIGO_LISTA")]
        public int DOMI_CODIGO_LISTA { get; set; }

        [Column("DOMI_ABREVIATURA")]
        [MaxLength(50)]
        public string DOMI_ABREVIATURA { get; set; }

        [Column("DOMI_DESCRIPCION")]
        [MaxLength(200)]
        public string DOMI_DESCRIPCION { get; set; }

        [Column("DOMI_TIPO_DOMINIO")]
        public int DOMI_TIPO_DOMINIO { get; set; }

        [Column("DOMI_ESTADO")]
        public bool DOMI_ESTADO { get; set; }

        public TtipoDominio TipoDominio { get; set; }
        public ICollection<Tlugar> Lugares { get; set; }
    }
}
