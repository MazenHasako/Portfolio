using System;
using System.Collections.Generic;

namespace Filmbewertung.Models;

public partial class Film
{
    public int Id { get; set; }

    public string Titel { get; set; } = null!;

    public virtual ICollection<FilmAbstimmung> FilmAbstimmungs { get; set; } = new List<FilmAbstimmung>();
}
