namespace ordination_test;

using shared.Model;

[TestClass]
public class OrdinationModelTest
{
    [TestMethod]
    public void DagligFastCalculatesDailyAndTotalDose()
    {
        Laegemiddel laegemiddel = new("Test", 1, 1, 1, "styk");
        DagligFast ordination = new(
            new DateTime(2026, 1, 1), new DateTime(2026, 1, 4), laegemiddel,
            2, 1, 1, 0);

        Assert.AreEqual(3, ordination.antalDage());
        Assert.AreEqual(4, ordination.doegnDosis(), 0.0001);
        Assert.AreEqual(12, ordination.samletDosis(), 0.0001);
    }

    [TestMethod]
    public void DagligSkaevCalculatesDailyAndTotalDose()
    {
        Laegemiddel laegemiddel = new("Test", 1, 1, 1, "styk");
        DagligSkæv ordination = new(
            new DateTime(2026, 1, 1), new DateTime(2026, 1, 3), laegemiddel,
            [new Dosis(new DateTime(1, 1, 1, 8, 0, 0), 1.5),
             new Dosis(new DateTime(1, 1, 1, 12, 0, 0), 2)]);

        Assert.AreEqual(3.5, ordination.doegnDosis(), 0.0001);
        Assert.AreEqual(7, ordination.samletDosis(), 0.0001);

        ordination.opretDosis(new DateTime(1, 1, 1, 18, 0, 0), 0.5);
        Assert.AreEqual(4, ordination.doegnDosis(), 0.0001);
    }

    [TestMethod]
    public void PNAcceptsDatesInsidePeriodAndAllowsMultipleDosesOnOneDay()
    {
        Laegemiddel laegemiddel = new("Test", 1, 1, 1, "styk");
        PN ordination = new(
            new DateTime(2026, 1, 1), new DateTime(2026, 1, 4), 2, laegemiddel);

        Assert.IsTrue(ordination.givDosis(new Dato { dato = new DateTime(2026, 1, 1) }));
        Assert.IsTrue(ordination.givDosis(new Dato { dato = new DateTime(2026, 1, 3) }));
        Assert.IsTrue(ordination.givDosis(new Dato { dato = new DateTime(2026, 1, 3) }));

        Assert.AreEqual(3, ordination.getAntalGangeGivet());
        Assert.AreEqual(6, ordination.samletDosis(), 0.0001);
        Assert.AreEqual(2, ordination.doegnDosis(), 0.0001);
    }

    [TestMethod]
    public void PNRejectsDatesOutsideStartInclusiveEndExclusivePeriod()
    {
        Laegemiddel laegemiddel = new("Test", 1, 1, 1, "styk");
        PN ordination = new(
            new DateTime(2026, 1, 1), new DateTime(2026, 1, 4), 2, laegemiddel);

        Assert.IsFalse(ordination.givDosis(new Dato { dato = new DateTime(2025, 12, 31) }));
        Assert.IsFalse(ordination.givDosis(new Dato { dato = new DateTime(2026, 1, 4) }));
        Assert.AreEqual(0, ordination.getAntalGangeGivet());
        Assert.AreEqual(0, ordination.doegnDosis(), 0.0001);
    }

    [TestMethod]
    public void PNDoseForSingleAdministrationIsTheAmountGiven()
    {
        Laegemiddel laegemiddel = new("Test", 1, 1, 1, "styk");
        PN ordination = new(
            new DateTime(2026, 1, 1), new DateTime(2026, 1, 4), 2.5, laegemiddel);
        ordination.givDosis(new Dato { dato = new DateTime(2026, 1, 2) });

        Assert.AreEqual(2.5, ordination.doegnDosis(), 0.0001);
    }
}
