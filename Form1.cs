/*
--SQL KOD
-- =========================
-- Osoba
-- =========================
CREATE TABLE Osoba (
    id INT PRIMARY KEY,
    ime VARCHAR(50) NOT NULL,
    prezime VARCHAR(50) NOT NULL,
    adresa VARCHAR(100),
    jmbg VARCHAR(13),
    email VARCHAR(100),
    pass VARCHAR(255),
    uloga VARCHAR(50)
);

-- =========================
-- Skolska_godina
-- =========================
CREATE TABLE Skolska_godina (
    id INT PRIMARY KEY,
    naziv VARCHAR(50) NOT NULL
);

-- =========================
-- Smer
-- =========================
CREATE TABLE Smer (
    id INT PRIMARY KEY,
    naziv VARCHAR(50) NOT NULL
);

-- =========================
-- Predmet
-- =========================
CREATE TABLE Predmet (
    id INT PRIMARY KEY,
    naziv VARCHAR(50) NOT NULL,
    razred INT NOT NULL
);

-- =========================
-- Odeljenje
-- =========================
CREATE TABLE Odeljenje (
    id INT PRIMARY KEY,
    razred INT NOT NULL,
    indeks VARCHAR(10),
    smer_id INT NOT NULL,
    razredni_id INT NOT NULL,
    godina_id INT NOT NULL,

    FOREIGN KEY (smer_id) REFERENCES Smer(id),
    FOREIGN KEY (razredni_id) REFERENCES Osoba(id),
    FOREIGN KEY (godina_id) REFERENCES Skolska_godina(id)
);

-- =========================
-- Upisnica
-- =========================
CREATE TABLE Upisnica (
    id INT PRIMARY KEY,
    osoba_id INT NOT NULL,
    odeljenje_id INT NOT NULL,

    FOREIGN KEY (osoba_id) REFERENCES Osoba(id),
    FOREIGN KEY (odeljenje_id) REFERENCES Odeljenje(id)
);

-- =========================
-- Raspodela
-- =========================
CREATE TABLE Raspodela (
    id INT PRIMARY KEY,
    nastavnik_id INT NOT NULL,
    godina_id INT NOT NULL,
    predmet_id INT NOT NULL,
    odeljenje_id INT NOT NULL,

    FOREIGN KEY (nastavnik_id) REFERENCES Osoba(id),
    FOREIGN KEY (godina_id) REFERENCES Skolska_godina(id),
    FOREIGN KEY (predmet_id) REFERENCES Predmet(id),
    FOREIGN KEY (odeljenje_id) REFERENCES Odeljenje(id)
);

-- =========================
-- Ocena
-- =========================
CREATE TABLE Ocena (
    id INT PRIMARY KEY,
    datum DATE NOT NULL,
    raspodela_id INT NOT NULL,
    ucenik_id INT NOT NULL,
    ocena INT NOT NULL,

    FOREIGN KEY (raspodela_id) REFERENCES Raspodela(id),
    FOREIGN KEY (ucenik_id) REFERENCES Osoba(id)
);
*/


using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace FormaOsoba
{
    public partial class Form1 : Form
    {
        // ------------- CONNECTION STRING -------------
        static private readonly string connectionString =
            @"Server=DESKTOP-6EBQ8M4\SQLEXPRESS;Database=EsDnevnik;Trusted_Connection=True;";

        public int trenutni = 0;
        public int n = BrojOsoba();

        

        public Form1()
        {
            InitializeComponent();
            if (n == 0)
            {
                MessageBox.Show("Dnevnik je prazan");
            }
            else {
                refreshuj();
            }
        }

        private void upisi(List<Osoba> podaci, int i) {

            if (i == -1) {
                textBox1.Text = "";
                textBox2.Text = "";
                textBox3.Text = "";
                textBox4.Text = "";
                textBox5.Text = "";
                textBox6.Text = "";
                textBox7.Text = "";
                textBox8.Text = "";
                return;

            }
            textBox1.Text = Convert.ToString(podaci[i].Id);
            textBox2.Text = Convert.ToString(podaci[i].Ime);
            textBox3.Text = Convert.ToString(podaci[i].Prezime);
            textBox4.Text = Convert.ToString(podaci[i].Adresa);
            textBox5.Text = Convert.ToString(podaci[i].Jmbg);
            textBox6.Text = Convert.ToString(podaci[i].Email);
            textBox7.Text = Convert.ToString(podaci[i].Pass);
            textBox8.Text = Convert.ToString(podaci[i].Uloga);
        }

        static private int BrojOsoba()
        {
            try
            {
                List<Osoba> osobe = GetAllOsobe();
                return osobe.Count;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
                return -1; // Return -1 if something goes wrong
            }
        }


        static public List<Osoba> GetAllOsobe()
        {
            List<Osoba> osobe = new List<Osoba>();

            string query = "SELECT id, ime, prezime, adresa, jmbg, email, pass, uloga FROM Osoba";

            using (SqlConnection conn = new SqlConnection(connectionString))
            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                conn.Open();

                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        Osoba o = new Osoba
                        {
                            Id = reader.GetInt32(0),
                            Ime = reader.GetString(1),
                            Prezime = reader.GetString(2),
                            Adresa = reader.IsDBNull(3) ? null : reader.GetString(3),
                            Jmbg = reader.IsDBNull(4) ? null : reader.GetString(4),
                            Email = reader.IsDBNull(5) ? null : reader.GetString(5),
                            Pass = reader.IsDBNull(6) ? null : reader.GetString(6),
                            Uloga = reader.IsDBNull(7) ? null : reader.GetString(7)
                        };

                        osobe.Add(o);
                    }
                }
            }

            return osobe;
        }

        //DODAVANJE OSOBE
        private void button2_Click_1(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(textBox1.Text) ||
                string.IsNullOrWhiteSpace(textBox2.Text) ||
                string.IsNullOrWhiteSpace(textBox3.Text) ||
                string.IsNullOrWhiteSpace(textBox4.Text) ||
                string.IsNullOrWhiteSpace(textBox5.Text) ||
                string.IsNullOrWhiteSpace(textBox6.Text) ||
                string.IsNullOrWhiteSpace(textBox7.Text) ||
                string.IsNullOrWhiteSpace(textBox8.Text))
            {
                MessageBox.Show("Popunite sva polja kako biste dodali novu osobu");
                return;
            }

            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                using (SqlCommand cmd = new SqlCommand(
                    "INSERT INTO Osoba (id, ime, prezime, adresa, jmbg, email, pass, uloga) " +
                    "VALUES (@id, @ime, @prezime, @adresa, @jmbg, @email, @pass, @uloga)", conn))
                {
                    // Add parameters
                    cmd.Parameters.AddWithValue("@id", int.Parse(textBox1.Text));
                    cmd.Parameters.AddWithValue("@ime", textBox2.Text);
                    cmd.Parameters.AddWithValue("@prezime", textBox3.Text);
                    cmd.Parameters.AddWithValue("@adresa", textBox4.Text);
                    cmd.Parameters.AddWithValue("@jmbg", textBox5.Text);
                    cmd.Parameters.AddWithValue("@email", textBox6.Text);
                    cmd.Parameters.AddWithValue("@pass", textBox7.Text);
                    cmd.Parameters.AddWithValue("@uloga", textBox8.Text);

                    conn.Open();
                    cmd.ExecuteNonQuery();
                }

                MessageBox.Show("Nova osoba uspešno dodata");

                // Optionally, clear textboxes after insertion
                foreach (var ctrl in this.Controls)
                {
                    if (ctrl is TextBox tb)
                        tb.Clear();
                }
                n = n + 1;
                refreshuj();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Greška pri dodavanju: {ex.Message}", "Greška", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        public void refreshuj()
        {
            List<Osoba> osobe = GetAllOsobe();
            n = osobe.Count;
            if (n == 0) {
                MessageBox.Show("Dnevnik je prazan");
                n = 0;
                trenutni = 0;
                upisi(osobe, -1);
                return;
            }


            upisi(osobe, trenutni);
        }

        //POMERANJE
        private void button3_Click(object sender, EventArgs e)
        {
            trenutni = 0;
            refreshuj();
        }

        private void button6_Click(object sender, EventArgs e)
        {
            trenutni = trenutni - 1;
            if (trenutni <= 0) {
                trenutni = 0;
            }
            refreshuj();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            trenutni = trenutni + 1;
            if (trenutni >= n-1)
            {
                trenutni = n-1;
            }
            refreshuj();
        }

        private void button7_Click(object sender, EventArgs e)
        {
            trenutni = n-1;
            refreshuj();
        }

        //INTERAKCIJA SA BAZOM
        private void button8_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(textBox1.Text))
            {
                MessageBox.Show("Morate uneti validan ID");
                return;
            }

            if (!int.TryParse(textBox1.Text, out int id))
            {
                MessageBox.Show("ID mora da bude validan ceo broj");
                return;
            }

            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                using (SqlCommand cmd = new SqlCommand("DELETE FROM Osoba WHERE id = @id", conn))
                {
                    cmd.Parameters.AddWithValue("@id", id);

                    conn.Open();
                    int rowsAffected = cmd.ExecuteNonQuery();

                    if (rowsAffected > 0)
                        MessageBox.Show("Osoba uspešno obrisana");
                    else
                        MessageBox.Show("Nepostojeći ID");
                }

                if (trenutni == n - 1)
                {
                    trenutni = n - 2;
                }
                n = n - 1;
                refreshuj();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Greška pri brisanju");
            }
        }

        private void button5_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(textBox1.Text))
            {
                MessageBox.Show("Morate da unesete važeći ID kako biste izmenili podatke osobe.");
                return;
            }

            if (!int.TryParse(textBox1.Text, out int id))
            {
                MessageBox.Show("ID mora da bude ceo broj koji nije ID druge osobe.");
                return;
            }

            // Validate all other textboxes (non-empty)
            if (string.IsNullOrWhiteSpace(textBox2.Text) ||
                string.IsNullOrWhiteSpace(textBox3.Text) ||
                string.IsNullOrWhiteSpace(textBox4.Text) ||
                string.IsNullOrWhiteSpace(textBox5.Text) ||
                string.IsNullOrWhiteSpace(textBox6.Text) ||
                string.IsNullOrWhiteSpace(textBox7.Text) ||
                string.IsNullOrWhiteSpace(textBox8.Text))
            {
                MessageBox.Show("Popunite sve podatke kako biste promenili podatke osobe.");
                return;
            }

            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                using (SqlCommand cmd = new SqlCommand(
                    "UPDATE Osoba SET ime = @ime, prezime = @prezime, adresa = @adresa, jmbg = @jmbg, email = @email, pass = @pass, uloga = @uloga " +
                    "WHERE id = @id", conn))
                {
                    // Add parameters with validation for datatypes if needed
                    cmd.Parameters.AddWithValue("@id", id);
                    cmd.Parameters.AddWithValue("@ime", textBox2.Text);
                    cmd.Parameters.AddWithValue("@prezime", textBox3.Text);
                    cmd.Parameters.AddWithValue("@adresa", textBox4.Text);
                    cmd.Parameters.AddWithValue("@jmbg", textBox5.Text);
                    cmd.Parameters.AddWithValue("@email", textBox6.Text);
                    cmd.Parameters.AddWithValue("@pass", textBox7.Text);
                    cmd.Parameters.AddWithValue("@uloga", textBox8.Text);

                    conn.Open();
                    int rowsAffected = cmd.ExecuteNonQuery();

                    if (rowsAffected > 0)
                        MessageBox.Show("Podaci uspešno izmenjeni");
                    else
                        MessageBox.Show("Nepostojeći ID");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Greška pri promeni podataka: {ex.Message}", "Greška", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }

    public class Osoba
    {
        public int Id { get; set; }
        public string Ime { get; set; }
        public string Prezime { get; set; }
        public string Adresa { get; set; }
        public string Jmbg { get; set; }
        public string Email { get; set; }
        public string Pass { get; set; }
        public string Uloga { get; set; }
    }
}
