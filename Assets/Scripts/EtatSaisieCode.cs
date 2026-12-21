namespace EtatsCadenas
{
    public class EtatSaisieCode : EtatCadenas
    {
        public override void OnEntrer(Cadenas cadenas)
        {
            cadenas.canvasCadenas.SetActive(true);
            cadenas.OuvrirInterface();

            cadenas.scriptCamera.enabled = false;
            cadenas.scriptDeplacement.enabled = false;
        }

        public override EtatCadenas OnExecuter(Cadenas cadenas)
        {
            if (cadenas.CodeCorrect)
            {
                return new EtatDeverrouille();
            }

            if (cadenas.FermetureDemandee)
            {
                return new EtatVerrouille();
            }

            return this;
        }

        public override void OnSortir(Cadenas cadenas)
        {
            cadenas.canvasCadenas.SetActive(false);
            cadenas.FermerInterface();

            cadenas.scriptCamera.enabled = true;
            cadenas.scriptDeplacement.enabled = true;
        }
    }
}