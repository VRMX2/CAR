using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace TP5
{
    public class Ouvrage
    {
        private String titre;
        private String type;

        public String Titre
        { set { titre = value; } get { return titre; } }

        public String Type
        { set { type = value; } get { return type; } }
    }
}