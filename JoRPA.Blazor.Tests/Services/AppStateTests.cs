using JoRPA.Blazor.Models;
using JoRPA.Blazor.Services;

namespace JoRPA.Blazor.Tests.Services;

/// <summary>
/// Unittests voor AppState - Beheer van globale applicatiestatus
/// Test gebruikersbeheer, rolselectie, werkplaatsoperaties en gegevensupdates
/// </summary>
public class AppStateTests
{
    private readonly AppState _appState;

    public AppStateTests()
    {
        _appState = new AppState();
        _appState.SeedTestData();
    }

    #region User Management Tests

    [Fact]
    public void CurrentUser_InitiallyNull()
    {
        Assert.Null(_appState.CurrentUser);
    }

    [Fact]
    public void SetCurrentUser_WithValidUser_SetsUser()
    {
        var user = new User
        {
            Id = "user-1",
            Name = "Jaap Jannsen",
            Initials = "JJ",
            Roles = new List<string> { "Installer" }
        };

        _appState.SetCurrentUser(user);

        Assert.NotNull(_appState.CurrentUser);
        Assert.Equal("user-1", _appState.CurrentUser.Id);
    }

    [Fact]
    public void SetCurrentUser_WithNull_ClearsUser()
    {
        var user = new User
        {
            Id = "user-1",
            Name = "Jaap Jannsen",
            Initials = "JJ",
            Roles = new List<string> { "Installer" }
        };
        _appState.SetCurrentUser(user);
        _appState.SetCurrentUser(null);

        Assert.Null(_appState.CurrentUser);
    }

    [Fact]
    public void Logout_ClearsUserAndRole()
    {
        var user = new User { Id = "user-1", Name = "John", Initials = "J", Roles = new List<string> { "Installer" } };
        _appState.SetCurrentUser(user);
        _appState.SetCurrentRole("Installer");

        _appState.Logout();

        Assert.Null(_appState.CurrentUser);
        Assert.Null(_appState.CurrentRole);
    }

    #endregion

    #region Role Management Tests

    [Fact]
    public void CurrentRole_InitiallyNull()
    {
        Assert.Null(_appState.CurrentRole);
    }

    [Fact]
    public void SetCurrentRole_WithValidRole_SetsRole()
    {
        _appState.SetCurrentRole("Installer");
        Assert.Equal("Installer", _appState.CurrentRole);
    }

    [Fact]
    public void SetCurrentRole_WithNull_ClearsRole()
    {
        _appState.SetCurrentRole("Installer");
        _appState.SetCurrentRole(null);
        Assert.Null(_appState.CurrentRole);
    }

    #endregion

    #region Worksite Tests

    [Fact]
    public void Worksites_NotEmpty()
    {
        Assert.NotEmpty(_appState.Worksites);
    }

    [Fact]
    public void GetWorksite_WithValidId_ReturnsWorksite()
    {
        var firstWorksite = _appState.Worksites.First();
        var worksite = _appState.GetWorksite(firstWorksite.Id);

        Assert.NotNull(worksite);
        Assert.Equal(firstWorksite.Id, worksite.Id);
    }

    [Fact]
    public void GetWorksite_WithInvalidId_ReturnsNull()
    {
        var worksite = _appState.GetWorksite("invalid-id-12345");
        Assert.Null(worksite);
    }

    #endregion

    #region Item Status Tests

    [Fact]
    public void UpdateItemStatus_WithValidIds_UpdatesStatus()
    {
        var worksite = _appState.Worksites.First();
        var item = worksite.Items.First();

        _appState.UpdateItemStatus(worksite.Id, item.Id, ItemStatus.Issue, "Completed", null);

        Assert.Equal(ItemStatus.Issue, item.Status);
    }

    [Fact]
    public void UpdateItemStatus_WithRemark_UpdatesRemark()
    {
        var worksite = _appState.Worksites.First();
        var item = worksite.Items.First();
        var remark = "Test remark";

        _appState.UpdateItemStatus(worksite.Id, item.Id, ItemStatus.Issue, remark, null);

        Assert.Equal(remark, item.Remark);
    }

    #endregion

    #region Note Tests

    [Fact]
    public void AddNote_WithValidData_AddsNote()
    {
        var worksite = _appState.Worksites.First();
        var countBefore = worksite.Notes.Count;

        _appState.AddNote(worksite.Id, "Test note", "John", false, null);

        Assert.Equal(countBefore + 1, worksite.Notes.Count);
    }

    [Fact]
    public void AddNote_WithFollowUp_IncludesAssignee()
    {
        var worksite = _appState.Worksites.First();

        _appState.AddNote(worksite.Id, "Follow up", "John", true, "Jane");

        var lastNote = worksite.Notes.Last();
        Assert.True(lastNote.IsFollowUp);
        Assert.Equal("Jane", lastNote.AssignedTo);
    }

    #endregion

    #region Material Tests

    [Fact]
    public void AddMaterial_WithValidData_AddsMaterial()
    {
        var worksite = _appState.Worksites.First();
        var countBefore = worksite.Materials.Count;
        var article = new Article { Code = "ART-001", Name = "Test Article", Unit = "pcs", Price = 10.50m };

        _appState.AddMaterial(worksite.Id, article, 5);

        Assert.Equal(countBefore + 1, worksite.Materials.Count);
    }

    [Fact]
    public void RemoveMaterial_WithValidId_RemovesMaterial()
    {
        var worksite = _appState.Worksites.First();
        var article = new Article { Code = "ART-001", Name = "Test", Unit = "pcs", Price = 10m };
        _appState.AddMaterial(worksite.Id, article, 5);
        var materialId = worksite.Materials.Last().Id;
        var countBefore = worksite.Materials.Count;

        _appState.RemoveMaterial(worksite.Id, materialId);

        Assert.Equal(countBefore - 1, worksite.Materials.Count);
    }

    #endregion

    #region Worked Hours Tests

    [Fact]
    public void AddWorkedHours_WithValidData_AddsHours()
    {
        var worksite = _appState.Worksites.First();
        var countBefore = worksite.WorkedHours.Count;

        _appState.AddWorkedHours(worksite.Id, "John", 8, "Installer", "Regular installation");

        Assert.Equal(countBefore + 1, worksite.WorkedHours.Count);
    }

    [Fact]
    public void AddWorkedHours_WithZeroHours_DoesNotAdd()
    {
        var worksite = _appState.Worksites.First();
        var countBefore = worksite.WorkedHours.Count;

        _appState.AddWorkedHours(worksite.Id, "John", 0, "Installer");

        Assert.Equal(countBefore, worksite.WorkedHours.Count);
    }

    #endregion

    #region Attendance Tests

    [Fact]
    public void RegisterArrival_WithValidData_SetsArrivalTime()
    {
        var worksite = _appState.Worksites.First();
        var arrivalTime = new DateTime(2026, 4, 8, 9, 0, 0);

        _appState.RegisterArrival(worksite.Id, arrivalTime);

        Assert.NotNull(worksite.Attendance);
        Assert.Equal(arrivalTime, worksite.Attendance.ArrivalTime);
    }

    [Fact]
    public void RegisterDeparture_WithValidData_SetsDepartureTime()
    {
        var worksite = _appState.Worksites.First();
        var departureTime = new DateTime(2026, 4, 8, 17, 0, 0);

        _appState.RegisterDeparture(worksite.Id, departureTime);

        Assert.NotNull(worksite.Attendance);
        Assert.Equal(departureTime, worksite.Attendance.DepartureTime);
    }

    [Fact]
    public void ClearAttendance_RemovesAttendance()
    {
        var worksite = _appState.Worksites.First();
        _appState.RegisterArrival(worksite.Id, DateTime.Now);
        Assert.NotNull(worksite.Attendance);

        _appState.ClearAttendance(worksite.Id);

        Assert.Null(worksite.Attendance);
    }

    #endregion

    #region Signature Tests

    [Fact]
    public void SaveSignature_WithValidData_SetsSignatureAndStatus()
    {
        var worksite = _appState.Worksites.First();

        _appState.SaveSignature(worksite.Id, "Jane Smith", "base64signaturedata");

        Assert.Equal("Jane Smith", worksite.CustomerName);
        Assert.Equal("base64signaturedata", worksite.SignatureData);
        Assert.Equal(WorksiteStatus.Completed, worksite.Status);
    }

    #endregion
}


