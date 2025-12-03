using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;

namespace RadarLib
{
    public class Dataservice 
    {
        
        private readonly MyContext _context = new MyContext();

        public Dataservice()
        {
            _context.Immatriculations.Load();
        }
        public List<Immatriculation> GetImmatriculations()
        {
            return _context.Immatriculations.ToList();
        }

        public void AddImmatriculations(string numero, int type, DateTime date)
        {
            Immatriculation superImmatriculation = new Immatriculation { Numero = numero, Type = type, Date = date};
            _context.Immatriculations.Add(superImmatriculation);
            _context.SaveChanges();
            
        }
        public string GetImmatriculation(int id)
        {
            var immatriculation = _context.Immatriculations.Find(id);
            if (immatriculation != null)
        {
            return immatriculation.Numero;
        }
            return null;
        }
        public void DeleteImmatriculation(int id)
        {
            var immatriculation = _context.Immatriculations.Find(id);
            if (immatriculation != null)
            {
                _context.Immatriculations.Remove(immatriculation);
                _context.SaveChanges();
            }
        }
        public void UpdateImmatriculation(int id, string numero, int type, DateTime date)
        {
            var immatriculation = _context.Immatriculations.Find(id);
            if (immatriculation != null)
            {
                immatriculation.Numero = numero;
                immatriculation.Type = type;
                immatriculation.Date = date;
                _context.SaveChanges();
            }
        }
    }
}
