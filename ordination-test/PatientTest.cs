namespace ordination_test;

using shared.Model;

[TestClass]
public class PatientTest
{
    [TestMethod]
    public void PatientHasName()
    {
        const string cpr = "160563-1234";
        const string navn = "John";

        Patient patient = new(cpr, navn, 83);

        Assert.AreEqual(navn, patient.navn);
    }
}
