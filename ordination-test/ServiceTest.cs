namespace ordination_test;

using Microsoft.EntityFrameworkCore;
using Service;
using Data;
using shared.Model;

[TestClass]
public class ServiceTest
{
    private DataService service = null!;
    private OrdinationContext context = null!;

    [TestInitialize]
    public void SetupBeforeEachTest()
    {
        var options = new DbContextOptionsBuilder<OrdinationContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;
        context = new OrdinationContext(options);
        service = new DataService(context);
        service.SeedData();
    }

    [TestMethod]
    public void GetPatienterReturnsSeededPatients()
    {
        Assert.IsTrue(service.GetPatienter().Count >= 5);
    }

    [TestMethod]
    public void OpretDagligFastStoresOrdinationForPatient()
    {
        Patient patient = service.GetPatienter().First();
        Laegemiddel laegemiddel = service.GetLaegemidler().First();

        DagligFast created = service.OpretDagligFast(
            patient.PatientId, laegemiddel.LaegemiddelId, 2, 1, 1, 0,
            new DateTime(2026, 1, 1), new DateTime(2026, 1, 4));

        Assert.AreEqual(2, service.GetDagligFaste().Count);
        Assert.AreEqual(3, service.GetPatienter()
            .Single(p => p.PatientId == patient.PatientId).ordinationer.Count);
        Assert.AreEqual(4, created.doegnDosis());
    }

    [TestMethod]
    public void OpretDagligSkaevStoresDoses()
    {
        Patient patient = service.GetPatienter().First();
        Laegemiddel laegemiddel = service.GetLaegemidler().First();
        Dosis[] doser =
        [
            new Dosis(new DateTime(1, 1, 1, 8, 0, 0), 1.5),
            new Dosis(new DateTime(1, 1, 1, 12, 0, 0), 2)
        ];

        DagligSkæv created = service.OpretDagligSkaev(
            patient.PatientId, laegemiddel.LaegemiddelId, doser,
            new DateTime(2026, 1, 1), new DateTime(2026, 1, 3));

        Assert.AreEqual(2, service.GetDagligSkæve().Count);
        Assert.AreEqual(3.5, created.doegnDosis(), 0.0001);
        Assert.AreEqual(7, created.samletDosis(), 0.0001);
    }

    [TestMethod]
    public void OpretPNStoresOrdination()
    {
        Patient patient = service.GetPatienter().First();
        Laegemiddel laegemiddel = service.GetLaegemidler().First();

        PN created = service.OpretPN(
            patient.PatientId, laegemiddel.LaegemiddelId, 2,
            new DateTime(2026, 1, 1), new DateTime(2026, 1, 4));

        Assert.AreEqual(5, service.GetPNs().Count);
        Assert.AreEqual(2, created.antalEnheder);
        Assert.AreEqual(3, service.GetPatienter()
            .Single(p => p.PatientId == patient.PatientId).ordinationer.Count);
    }

    [TestMethod]
    public void OpretPNRejectsPeriodWithoutPositiveLength()
    {
        Patient patient = service.GetPatienter().First();
        Laegemiddel laegemiddel = service.GetLaegemidler().First();
        DateTime date = new(2026, 1, 1);

        Assert.ThrowsException<ArgumentException>(() => service.OpretPN(
            patient.PatientId, laegemiddel.LaegemiddelId, 1, date, date));
    }

    [TestMethod]
    public void OpretPNRejectsUnknownPatient()
    {
        Laegemiddel laegemiddel = service.GetLaegemidler().First();

        Assert.ThrowsException<KeyNotFoundException>(() => service.OpretPN(
            -1, laegemiddel.LaegemiddelId, 1,
            new DateTime(2026, 1, 1), new DateTime(2026, 1, 2)));
    }

    [TestMethod]
    public void OpretPNRejectsUnknownMedicine()
    {
        Patient patient = service.GetPatienter().First();

        Assert.ThrowsException<KeyNotFoundException>(() => service.OpretPN(
            patient.PatientId, -1, 1,
            new DateTime(2026, 1, 1), new DateTime(2026, 1, 2)));
    }

    [TestMethod]
    public void GetAnbefaletDosisPerDøgnUsesPatientWeightAndMedicineFactor()
    {
        Patient patient = service.GetPatienter().Single(p => p.navn == "Jane Jensen");
        Laegemiddel laegemiddel = service.GetLaegemidler()
            .Single(l => l.navn == "Acetylsalicylsyre");

        double recommended = service.GetAnbefaletDosisPerDøgn(
            patient.PatientId, laegemiddel.LaegemiddelId);

        Assert.AreEqual(9.51, recommended, 0.0001);
    }

    [TestMethod]
    public void GetAnbefaletDosisPerDøgnUsesWeightCategoryBoundaries()
    {
        Laegemiddel laegemiddel = service.GetLaegemidler()
            .Single(l => l.navn == "Acetylsalicylsyre");
        (Patient patient, double expected)[] cases =
        [
            (new Patient("100000-0001", "Under 25 kg", 24.9), 2.49),
            (new Patient("100000-0002", "Exactly 25 kg", 25), 3.75),
            (new Patient("100000-0003", "Exactly 120 kg", 120), 18),
            (new Patient("100000-0004", "Over 120 kg", 120.1), 19.216)
        ];

        foreach ((Patient patient, _) in cases)
        {
            context.Patienter.Add(patient);
        }
        context.SaveChanges();

        foreach ((Patient patient, double expected) in cases)
        {
            double actual = service.GetAnbefaletDosisPerDøgn(
                patient.PatientId, laegemiddel.LaegemiddelId);
            Assert.AreEqual(expected, actual, 0.0001, patient.vaegt.ToString());
        }
    }

}
