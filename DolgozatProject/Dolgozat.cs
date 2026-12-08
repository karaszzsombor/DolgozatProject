namespace DolgozatProject
{
    public class Dolgozat
    {
        internal List<int> pontok;

        public Dolgozat()
        {
            this.pontok = new List<int>();
        }

        public List<int> Pontok { get => pontok; set => pontok = value; }

        public void PontFelvesz(int x)
        {
            if( x < -1 || x > 100)
            {
                throw new ArgumentException("0-100 között lehet a pontszám.(-1, ha nem írt dolgozatot)");
            }
            pontok.Add(x);
        }
        public bool MindenkiMegirta()
        {
            if(pontok.Count == 0)
            {
                throw new InvalidOperationException("Nincsenek pontszámok");
            }
            foreach(int pont in pontok)
            {
                if(pont == -1)
                {
                    return false;
                }
            }
            return true;
        }

        public int Bukas
        {
            get
            {
                if (pontok.Count == 0)
                {
                    throw new InvalidOperationException("Nincsenek pontszámok");
                }
                int bukott = 0;
                foreach(int pont in Pontok)
                {
                    if(pont < 50)
                    {
                        bukott++;
                    }
                }
                return bukott;
            }
        }

        public int Elegseges
        {
            get
            {
                if (pontok.Count == 0)
                {
                    throw new InvalidOperationException("Nincsenek pontszámok");
                }
                int elegseges = 0;
                foreach(int pont in Pontok)
                {
                    if(50 <= pont && pont <= 60)
                    {
                        elegseges++;
                    }
                }
                return elegseges;
            }
        }


        public int Kozepes
        {
            get
            {
                if (pontok.Count == 0)
                {
                    throw new InvalidOperationException("Nincsenek pontszámok");
                }
                int kozepes = 0;
                foreach (int pont in Pontok)
                {
                    if (61 <= pont && pont <= 70)
                    {
                        kozepes++;
                    }
                }
                return kozepes;
            }
        }

        public int Jo
        {
            get
            {
                if (pontok.Count == 0)
                {
                    throw new InvalidOperationException("Nincsenek pontszámok");
                }
                int jo = 0;
                foreach (int pont in Pontok)
                {
                    if (71 <= pont && pont <= 80)
                    {
                        jo++;
                    }
                }
                return jo;
            }
        }

        public int Jeles
        {
            get
            {
                if (pontok.Count == 0)
                {
                    throw new InvalidOperationException("Nincsenek pontszámok");
                }
                int jeles = 0;
                foreach (int pont in Pontok)
                {
                    if (81 <= pont)
                    {
                        jeles++;
                    }
                }
                return jeles;
            }
        }


        public bool Gyanus(int kivalok)
        {
            if (kivalok < 0) throw new ArgumentException("Kiváló tanulók száma legalább 0!");

            if (Jeles > kivalok) return true;
            else return false;
        }

        public bool Ervenytelen
        {
            get
            {
                if (pontok.Count == 0)
                {
                    throw new InvalidOperationException("Nincsenek pontszámok");
                }
                int nem_irt = 0;
                foreach(int pont in Pontok)
                {
                    if (pont == -1)
                    {
                        nem_irt++;
                    }
                }
                if (nem_irt*2 >= Pontok.Count) return true;
                else return false;
            }
        }

    }
}
