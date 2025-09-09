using System.Text;

namespace ApiFakeSiac.Util
{
    public class Generations
    {

        private static readonly Random random = new Random();

        public static string GerarIE(int tamanho = 12)
        {
            if (tamanho < 9 || tamanho > 12)
                throw new ArgumentException("A inscrição estadual deve ter entre 9 e 12 dígitos.");

            var sb = new StringBuilder();
            for (int i = 0; i < tamanho; i++)
            {
                sb.Append(random.Next(0, 10)); // adiciona dígitos de 0 a 9
            }
            return sb.ToString();
        }


        ///////////////////////////////////////////////////////////////////////////////////////
        ///////////////////////////////////////////////////////////////////////////////////////
        ///////////////////////////////////////////////////////////////////////////////////////
        ///

        private static readonly List<string> Prefixos = new()
        {
            "Comercial", "Indústria", "Distribuidora", "Construtora",
            "Agro", "Tecno", "Editora", "Transportes", "Serviços",
            "Mercantil", "Comércio", "Fábrica", "Cooperativa",
            "Atacadista", "Varejista", "Exportadora", "Importadora",
            "Madeireira", "Metalúrgica", "Confecções", "Farmacêutica",
            "Bebidas", "Alimentos", "Laticínios", "Automotiva",
            "Engenharia", "Arquitetura", "Mecânica", "Informática",
            "Digital", "Financeira", "Corretora", "Imobiliária",
            "Turismo", "Hotelaria", "Restaurante", "Padaria",
            "Supermercado", "Eletro", "Energética", "Petroquímica",
            "Mineração", "Têxtil", "Plásticos", "Papelaria",
            "Livraria", "Comunicações", "Publicidade", "Marketing",
            "Consultoria", "Assessoria", "Clínica", "Laboratório",
            "Hospitalar", "Seguros", "Manutenção", "Logística"
        };

        private static readonly List<string> Nomes = new()
        {
            "Silva", "Santos", "Oliveira", "Souza", "Costa", "Lima",
            "Ferreira", "Carvalho", "Gomes", "Ribeiro", "Mendes", "Almeida",
            "Nascimento", "Araujo", "Fernandes", "Barbosa", "Rocha",
            "Dias", "Martins", "Pereira", "Correia", "Batista", "Ramos",
            "Teixeira", "Cardoso", "Moreira", "Cavalcanti", "Monteiro",
            "Moura", "Sales", "Andrade", "Peixoto", "Farias", "Freitas",
            "Rezende", "Pires", "Figueiredo", "Miranda", "Cunha",
            "Vieira", "Tavares", "Moraes", "Xavier", "Queiroz",
            "Machado", "Paiva", "Torres", "Barros", "Pinheiro",
            "Nogueira", "Araújo", "Campos", "Viana", "Amaral",
            "Assis", "Prado", "Brandão", "Gaspar", "Medeiros",
            "Bezerra", "Brito", "Antunes", "Drumond", "Castro"
        };


        private static readonly List<string> Sufixos = new()
        {
            "Ltda", "LTDA", "S/A", "SA", "EIRELI", "ME", "EPP",
            "do Brasil", "Nacional", "Internacional",
            "Comércio de Alimentos", "Comércio de Bebidas", "Comércio de Roupas",
            "Participações", "Participações e Investimentos",
            "Importadora", "Exportadora", "Importação e Exportação",
            "Indústria e Comércio", "Indústria de Alimentos", "Indústria Têxtil",
            "Serviços Gerais", "Consultoria Empresarial", "Tecnologia",
            "Agropecuária", "Construções", "Incorporações", "Transportes",
            "Logística", "Distribuidora", "Farmacêutica", "Financeira"
        };


        public static string GerarRazaoSocial()
        {
            string prefixo = Prefixos[random.Next(Prefixos.Count)];
            string nome = Nomes[random.Next(Nomes.Count)];
            string sufixo = Sufixos[random.Next(Sufixos.Count)];

            return $"{prefixo} {nome} {sufixo}";
        }

        ///////////////////////////////////////////////////////////////////////////////
        ///////////////////////////////////////////////////////////////////////////////
        ///////////////////////////////////////////////////////////////////////////////
        ///


        private static readonly List<string> Conectores = new()
        {
            "Lab", "Pro", "Edu", "&", "-", "Estadual", "Federal"
        };

        public static string GerarNomeFantasia()
        {
            string prefixo = Prefixos[random.Next(Prefixos.Count)];
            string nucleo1 = Nomes[random.Next(Nomes.Count)];
            string nucleo2 = Nomes[random.Next(Nomes.Count)];
            string conector = Conectores[random.Next(Conectores.Count)];

            return $"{prefixo} {nucleo1} {conector} {nucleo2}";
        }

        ////////////////////////////////////////////////////////////////////////////////
        ////////////////////////////////////////////////////////////////////////////////
        ////////////////////////////////////////////////////////////////////////////////
        ///

        private static readonly List<string> Dominios = new()
        {
            "@gmail.com", "@yahoo.com", "@outlook.com", "@hotmail.com",
            "@empresa.com", "@techmail.com", "@startup.io", "@digital.net",
            "@webmail.com", "@mycompany.org", "@fastmail.com", "@inbox.com",
            "@protonmail.com", "@mailbox.org", "@cloudmail.com", "@onlinemail.net",
            "@techcorp.com", "@innovate.io", "@virtualmail.com", "@smartmail.org",
            "@companymail.com", "@example.com", "@testmail.net", "@devmail.io"
        };

        public static string GerarEmail()
        {

            string nome = Nomes[random.Next(Nomes.Count)];
            int numero = random.Next(1, 9999); // Adiciona número aleatório
            string dominio = Dominios[random.Next(Dominios.Count)];

            return $"{nome}{numero}{dominio}";
        }

        ////////////////////////////////////////////////////////////////////////////////
        ////////////////////////////////////////////////////////////////////////////////
        ////////////////////////////////////////////////////////////////////////////////
        ///

        public static string GerarDDD()
        {
            int numero = random.Next(10, 99); 
            return $"0{numero}";
        }


        ////////////////////////////////////////////////////////////////////////////////
        ////////////////////////////////////////////////////////////////////////////////
        ////////////////////////////////////////////////////////////////////////////////
        ///

        public static string GerarTelefone()
        {
            int numero = random.Next(10000000, 100000000);
            return $"9{numero}";
        }

        ////////////////////////////////////////////////////////////////////////////////
        ////////////////////////////////////////////////////////////////////////////////
        ////////////////////////////////////////////////////////////////////////////////
        ///

        public static string GerarFax()
        {
            int ddd = random.Next(10, 100);
            int numero = random.Next(10000000, 100000000);
            return $"{ddd}{numero}";
        }

        ///////////////////////////////////////////////////////////////////////////////
        ///////////////////////////////////////////////////////////////////////////////
        ///////////////////////////////////////////////////////////////////////////////
        ///

        private static readonly List<string> PrefixosRua = new()
        {
            "Rua", "Avenida", "Alameda", "Travessa", "Praça", "Largo",
            "Viela", "Estrada", "Rodovia", "Boulevard", "Via", "Passeio",
            "Jardim", "Rua do Sol", "Rua das Acácias", "Rua do Comércio",
            "Rua Nova", "Rua Velha", "Rua Central", "Acesso"
        };

        private static readonly List<string> Adjetivos = new()
        {
            "Nova", "Da Paz", "Das Flores", "Do Sol", "Jardim", "Central", "Bela", "Dos Pássaros",
            "Do Carmo", "Da Esperança", "Do Horizonte", "Das Acácias", "Da Liberdade", "Do Amor",
            "Do Luar", "Do Vale", "Das Palmeiras", "Do Mar", "Do Bosque", "Das Estrelas",
            "Do Campo", "Do Ouro", "Do Cedro", "Do Cedrinho", "Da Serra", "Do Lago", "Do Pinhal"
        };

        private static readonly List<string> Substantivos = new()
        {
            "Acácias", "Liberdade", "América", "Jardim", "Esperança", "União", "Estrela", "Horizonte",
            "Sol", "Mar", "Luz", "Vale", "Bosque", "Rosa", "Cedro", "Palmeira",
            "Montanha", "Rio", "Lago", "Céu", "Vento", "Aurora", "Campos", "Serra",
            "Jasmim", "Alvorada", "Aurora", "Pinhal", "Horizonte", "Olímpica", "Flor", "Esperança"
        };

        public static string GerarEndereco()
        {

            string prefixo = PrefixosRua[random.Next(PrefixosRua.Count)];
            string adjetivo = Adjetivos[random.Next(Adjetivos.Count)];
            string substantivo = Substantivos[random.Next(Substantivos.Count)];

            return $"{prefixo} {adjetivo} {substantivo}";
        }


        ///////////////////////////////////////////////////////////////////////////////
        ///////////////////////////////////////////////////////////////////////////////
        ///////////////////////////////////////////////////////////////////////////////

        private static readonly List<string> Bairros = new()
        {
            "Centro", "Jardim América", "Vila Nova", "Bela Vista", "São José",
            "Morumbi", "Copacabana", "Ipanema", "Liberdade", "Boa Vista",
            "Vila Mariana", "Jardim Europa", "Santa Cecília", "Botafogo", "Barra da Tijuca",
            "Savassi", "Lagoa", "Higienópolis", "Moema", "Centro Histórico",
            "Parque das Nações", "Alphaville", "Ponte Preta", "Cidade Jardim", "Vila Olímpia",
            "Jardim Paulista", "Centro Sul", "Praia Grande", "Vila Velha", "Nova Petrópolis",
            "Cidade Nova", "Parque Industrial", "Monte Alegre", "Vale Verde", "Residencial das Flores",
            "Jardim Botânico", "Vila Rica", "Vila Nova Esperança", "Centro Norte", "Santa Maria"
        };


        public static string GerarBairro()
        {
            string bairro = Bairros[random.Next(Bairros.Count)];
            return $"{bairro}";
        }

        ////////////////////////////////////////////////////////////////////////////////
        ////////////////////////////////////////////////////////////////////////////////
        ////////////////////////////////////////////////////////////////////////////////
        ///

        public static string GerarCep()
        {
            int numero = random.Next(1000000, 10000000);
            return $"9{numero}";
        }

        ////////////////////////////////////////////////////////////////////////////////
        ////////////////////////////////////////////////////////////////////////////////
        ////////////////////////////////////////////////////////////////////////////////
        ///

        public static string GerarNumero()
        {
            int numero = random.Next(1, 1000);
            return $"9{numero}";
        }


        ////////////////////////////////////////////////////////////////////////////////
        ////////////////////////////////////////////////////////////////////////////////
        ////////////////////////////////////////////////////////////////////////////////
        ///

        public static string GerarCpf(bool comPontos)
        {

            int n1 = random.Next(0, 10);
            int n2 = random.Next(0, 10);
            int n3 = random.Next(0, 10);
            int n4 = random.Next(0, 10);
            int n5 = random.Next(0, 10);
            int n6 = random.Next(0, 10);
            int n7 = random.Next(0, 10);
            int n8 = random.Next(0, 10);
            int n9 = random.Next(0, 10);

            // Cálculo do primeiro dígito verificador
            int d1 = 11 - ((n1 * 10 + n2 * 9 + n3 * 8 + n4 * 7 + n5 * 6 + n6 * 5 + n7 * 4 + n8 * 3 + n9 * 2) % 11);
            if (d1 >= 10) d1 = 0;

            // Cálculo do segundo dígito verificador
            int d2 = 11 - ((n1 * 11 + n2 * 10 + n3 * 9 + n4 * 8 + n5 * 7 + n6 * 6 + n7 * 5 + n8 * 4 + n9 * 3 + d1 * 2) % 11);
            if (d2 >= 10) d2 = 0;

            if (comPontos)
                return $"{n1}{n2}{n3}.{n4}{n5}{n6}.{n7}{n8}{n9}-{d1}{d2}";
            else
                return $"{n1}{n2}{n3}{n4}{n5}{n6}{n7}{n8}{n9}{d1}{d2}";
        }

        public static string GerarCnpj(bool comPontos)
        {

            int n1 = random.Next(0, 10);
            int n2 = random.Next(0, 10);
            int n3 = random.Next(0, 10);
            int n4 = random.Next(0, 10);
            int n5 = random.Next(0, 10);
            int n6 = random.Next(0, 10);
            int n7 = random.Next(0, 10);
            int n8 = random.Next(0, 10);
            int n9 = 0;  // fixo
            int n10 = 0; // fixo
            int n11 = 0; // fixo
            int n12 = 1; // fixo

            // Cálculo do primeiro dígito verificador
            int d1 = 11 - ((n1 * 5 + n2 * 4 + n3 * 3 + n4 * 2 + n5 * 9 + n6 * 8 + n7 * 7 + n8 * 6 + n9 * 5 + n10 * 4 + n11 * 3 + n12 * 2) % 11);
            if (d1 >= 10) d1 = 0;

            // Cálculo do segundo dígito verificador
            int d2 = 11 - ((n1 * 6 + n2 * 5 + n3 * 4 + n4 * 3 + n5 * 2 + n6 * 9 + n7 * 8 + n8 * 7 + n9 * 6 + n10 * 5 + n11 * 4 + n12 * 3 + d1 * 2) % 11);
            if (d2 >= 10) d2 = 0;

            if (comPontos)
                return $"{n1}{n2}.{n3}{n4}{n5}.{n6}{n7}{n8}/{n9}{n10}{n11}{n12}-{d1}{d2}";
            else
                return $"{n1}{n2}{n3}{n4}{n5}{n6}{n7}{n8}{n9}{n10}{n11}{n12}{d1}{d2}";
        }
    }
}
