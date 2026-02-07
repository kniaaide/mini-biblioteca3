using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace mini_biblioteca3
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string Titulo { get; set; } = string.Empty;
    public string Autor { get; set; } = string.Empty;
    public string ISBN { get; set; } = string.Empty;
    public int Anio { get; set; }
    public string Editorial { get; set; } = string.Empty;

    public override string ToString()
    {
        return $"Título: {Titulo}\nAutor: {Autor}\nISBN: {ISBN}\nAño: {Anio}\nEditorial: {Editorial}\nId: {Id}";
    }
}
