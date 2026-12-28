using System;
using System.Collections.Generic;

public class Mage
{
    public string Nom { get; }
    public int Pv { get; set; }
    public int PvMax { get; set; }
    public int Attaque { get; }
    public int Defense { get; }
    public int Foi { get; set; }
    public int Mana { get; set; }
    public string Role { get; set; }
    public int BonusAttaque { get; set; }
    public int BonusDefense { get; set; }
    public int BonusFoi { get; set; }

    public Mage(string nom, int pv, int pvmax, int attaque, int defense, int foi, int mana)
    {
        Nom = nom;
        Pv = pv;
        PvMax = pvmax;
        Attaque = attaque;
        Defense = defense;
        Foi = foi;
        Mana = mana;
        BonusDefense = 0;
        BonusAttaque = 0;
        BonusFoi = 0;
    }

    public void Degats(Mage Mage2)
    {
        int degats = Math.Max(1, Attaque - Mage2.Defense);
        Mage2.Pv = Math.Max(0, Mage2.Pv - degats);

    }

    public bool AttribuerRole(string role)
    {
        bool attribution = false;
        if (role.ToLower() == "attaquant")
        {
            if (Attaque >= 10)
            {
                Role = role;
                attribution = true;
            }
            else
            {
                Console.WriteLine("nescéssite 10 d'attaque ou plus pour prendre ce role");
            }
        }
        else if(role.ToLower() == "defenseur")
        {
            if (Defense >= 10)
            {
                Role = role;
                attribution = true;
            }
            else
            {
                Console.WriteLine("nescéssite 10 de défense ou plus pour prendre ce role");
            }
        }
        else if(role.ToLower() == "soutiens")
        {
            if (Foi >= 10)
            {
                Role = role;
                attribution = true;
            }
            else
            {
                Console.WriteLine("nescéssite 10 de Foi ou plus pour prendre ce role");
            }
        }
        else
        {
            Console.WriteLine("Role inconnue");
        }
        return attribution;
    }

    public void reinitialiseBonus()
    {
        BonusAttaque = 0;
        BonusDefense = 0;
        BonusFoi = 0;
    }

    public void capaciter(List<Mage> allie, List<Mage> ennemies)
    {
        switch (Role.ToLower())
        {
            case "attaquant":
                if (Attaque >= 30 && Mana>=30)
                {
                    PresenceDivine(ennemies);
                    Mana -= 30;
                }
                else if (Attaque >= 10 && Mana>=10)
                {
                    Zoltrac(ennemies);
                    Mana -= 10;
                }
                break;
            case "defenseur":
                if (Defense >= 30 && Mana>=30)
                {
                    Infinie(allie);
                    Mana -= 30;
                }
                else if (Defense >= 10 && Mana>=10)
                {
                    Barriere();
                    Mana -= 10;
                }
                break;
            case "soutiens":
                if (Foi >= 30 && Mana>=30)
                {
                    AuraDePuissance(allie);
                    Mana -= 30;
                }
                else if (Foi >= 10 && Mana>=10)
                {
                    LumiereSacre(allie);
                    Mana -= 10;
                }
                break;
        }
            
    }

    public void Zoltrac(List<Mage> ennemis)
    {
        List<Mage> defenseurs = new List<Mage>();
        List<Mage> autres = new List<Mage>();
        foreach (Mage ennemi in ennemis)
        {
            if (ennemi.Role.ToLower() == "defenseur" && ennemi.Pv>0)
            {
                defenseurs.Add(ennemi);
            }
            else if (ennemi.Pv > 0)
            {
                autres.Add(ennemi);
            }
        }
        if (defenseurs.Count>0)
        {
            Mage cible = defenseurs[Random.Shared.Next(defenseurs.Count)];
            int degats = Math.Max(1, (Attaque + BonusAttaque) - (cible.Defense + cible.BonusDefense));
            cible.Pv = Math.Max(0, cible.Pv - degats);
        }
        else if(autres.Count>0)
        {
            Mage cible = autres[Random.Shared.Next(autres.Count)];
            int degats = Math.Max(1, (Attaque + BonusAttaque) - (cible.Defense + cible.BonusDefense));
            cible.Pv = Math.Max(0, cible.Pv - degats);
        }
    }
    
    public void PresenceDivine(List<Mage> ennemis)
    {
        bool defenseur = false;
        List<Mage> nondefenseur = new List<Mage>();
        foreach (Mage ennemi in ennemis)
        {
            if (ennemi.Role.ToLower() == "defenseur" && ennemi.Pv>0)
            {
                int degats = Math.Max(1, (Attaque + BonusAttaque)/2 - (ennemi.Defense + ennemi.BonusDefense));
                ennemi.Pv = Math.Max(0, ennemi.Pv - degats);
                defenseur = true;
            }
            else if (ennemi.Pv > 0)
            {
                nondefenseur.Add(ennemi);
            }
        }
        if(!defenseur && nondefenseur.Count>0)
        {
            foreach (Mage cible in nondefenseur)
            {
                int degats = Math.Max(1, (Attaque + BonusAttaque)/2 - (cible.Defense + cible.BonusDefense));
                cible.Pv = Math.Max(0, cible.Pv - degats);
            }
        }
    }

    public void Barriere()
    {
        BonusDefense += Defense / 2;
    }

    public void Infinie(List<Mage> allies)
    {
        bool defenseur = false;
        List<Mage> nondefenseur = new List<Mage>();
        foreach (Mage allie in allies)
        {
            if (allie.Role.ToLower() == "defenseur" && allie.Pv>0)
            {
                allie.BonusDefense += Defense/4;
                defenseur = true;
            }
            else if (allie.Pv > 0)
            {
                nondefenseur.Add(allie);
            }
        }
        if(!defenseur && nondefenseur.Count>0)
        {
            foreach (Mage cible in nondefenseur)
            {
                cible.BonusDefense += Defense/4;
            }
        }
    }

    public void LumiereSacre(List<Mage> allies)
    {
        List<Mage> defenseurs = new List<Mage>();
        List<Mage> autres = new List<Mage>();
        foreach (Mage allie in allies)
        {
            if (allie.Role.ToLower() == "defenseur" && allie.Pv>0)
            {
                defenseurs.Add(allie);
            }
            else if (allie.Pv > 0 && allie != this)
            {
                autres.Add(allie);
            }
        }
        
        if (defenseurs.Count>0)
        {
            Mage cible = defenseurs[Random.Shared.Next(defenseurs.Count)];
            cible.Pv = Math.Min(cible.PvMax, cible.Pv + Foi);
        }
        else if(autres.Count>0)
        {
            Mage cible = autres[Random.Shared.Next(autres.Count)];
            cible.Pv = Math.Min(cible.PvMax, cible.Pv + Foi);
        }
    }

    public void AuraDePuissance(List<Mage> allies)
    {
        bool defenseur = false;
        List<Mage> nondefenseur = new List<Mage>();
        foreach (Mage allie in allies)
        {
            if (allie.Pv > 0 && allie != this)
            {
                switch (allie.Role.ToLower())
                {
                    case "attaquant":
                        if (allie.Attaque >= 10)
                        {
                            allie.BonusAttaque += (Foi+BonusFoi) / 5;
                        }
                        break;
                    case "defenseur":
                        if (allie.Defense >= 10)
                        {
                            allie.BonusDefense += (Foi+BonusFoi) / 5;
                        }
                        break;
                    case "soutiens":
                        if (allie.Foi >= 10)
                        {
                            allie.BonusFoi += (Foi+BonusFoi) / 5;
                        }
                        break;
                }
            }
        }
    }
}




public static class ListeMages
{
    public static List<Mage> Creer()
    {
        return new List<Mage>
        {
            // Nom, PV, PvMax, attaque, défense, Pouvoir
        };
    }
}



