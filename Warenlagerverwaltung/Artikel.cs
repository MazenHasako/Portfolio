using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace WarenlagerEF
{
    public class Artikel
    {
        
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
	public int Id { get; set; }
        public string _bezeichnung { get; set; } = string.Empty;
        public double _preis { get; set; }
        public int _istbestand { get; set; }
        public int _höchstbestand { get; set; }
        public int _verbrauch { get; set; }
        public int _bestelldauerTagen { get; set; }
        int _meldebestand { get; set; }
        int _bestellvorschlag { get; set; }
        public int GetArtikelNR()
        {
            return Id;
        }
        public double GetPreis()
        {
            return _preis;
        }
        public int GetVerbrauchProTag()
        {
            return _verbrauch;
        }
        public int GetBestelldauer()
        {
            return _bestelldauerTagen;
        }
        public string GetBezeichnung()
        {
            return _bezeichnung;
        }
        public int GetIstbestand()
        {
            return _istbestand;
        }
        public int GetHöchstbestand()
        {
            return _höchstbestand;
        }
        public override string ToString()
        {
            return $"{_bezeichnung} mit der ArtikelNr {Id}:\nIstbestand: {_istbestand}" +
                $"\nHöchstbestand: {_höchstbestand}\nPreis: {_preis}\nVerbrauch PRo Tag: {_verbrauch}" +
                $"\nBestelldauer in Tagen: {_bestelldauerTagen}";
        }
        public void AusgabeBestellvorschlag()
        {
            Console.WriteLine($"Wir haben {_istbestand} Stück von dem Artikel {_bezeichnung}");
            _meldebestand = _verbrauch * (_bestelldauerTagen + 2);
            Console.WriteLine($"Meldebestand ist: {_meldebestand}");
            if (_istbestand <= _meldebestand)
            {
                _bestellvorschlag = _meldebestand - _istbestand;
                Console.WriteLine($"Ein Bestellvorschlag ist: {_bestellvorschlag}");
            }
            else
            {
                _bestellvorschlag = 0;
                Console.WriteLine($"Ein Bestellvorschlag ist: {_bestellvorschlag}");
            }
        }
        public int GetMeldebestand()
        {
            _meldebestand = _verbrauch * (_bestelldauerTagen + 2);
            return _meldebestand;
        }
        public int GetBestellvorschlag()
        {
            _meldebestand = GetMeldebestand();

            if (_istbestand <= _meldebestand)
            {
                _bestellvorschlag = _meldebestand - _istbestand;
            }
            else
            {
                _bestellvorschlag = 0;
            }
            return _bestellvorschlag;
        }
    }
}
