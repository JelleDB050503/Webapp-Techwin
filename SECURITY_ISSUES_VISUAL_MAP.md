# Security Issues - Visual Reference Guide

## 🗺️ Issues Map by File

```
JoRPA.Blazor/
├── Constants/
│   └── AppConstants.cs ⚠️ HIGH
│       └── Line 108: Hardcoded BASE_URL
│
├── Properties/
│   └── launchSettings.json ⚠️ HIGH
│       └── Line 9: HTTP instead of HTTPS
│
├── Services/
│   ├── AuthService.cs ⚠️ HIGH
│   │   └── Line 37: Hardcoded fallback URL
│   │
│   ├── AppState.cs ℹ️ INFO
│   │   ├── Line 594: SeedTestData (only for tests)
│   │   └── Session timeout needed
│   │
│   ├── MapsService.cs 🟢 LOW
│   │   ├── Line 40: Console.WriteLine (should be Debug.WriteLine)
│   │   └── Line 61: Console.WriteLine (should be Debug.WriteLine)
│   │
│   └── ErrorService.cs ✅ GOOD
│       └── Line 246: Proper DEBUG conditional logging
│
├── Services/ConfigurationService.cs 🟢 LOW
│   ├── Line 18-21: Test user names (should be generic)
│   └── Line 14, 26: TODO comments (move to GitHub Issues)
│
└── wwwroot/
    └── appsettings.json ℹ️ INFO
        └── Line 9: "BaseUrl": "http://localhost:8000"
```

---

## 📍 Issue Details by Location

### HIGH PRIORITY ⚠️

#### 1️⃣ File: `Constants/AppConstants.cs`
```csharp
108 |  public const string BASE_URL = "https://api.jorpa.internal/api";  ❌ DELETE
```
- **Issue:** Hardcoded production URL
- **Risk:** URLs exposed in version control
- **Fix:** Remove this constant entirely
- **Impact:** Line count: -1

---

#### 2️⃣ File: `Services/AuthService.cs`
```csharp
26 | private string GetApiUrl()
27 | {
...
37 |     return "https://api.jorpa.internal";  ❌ REMOVE
38 | }
```
- **Issue:** Hardcoded fallback URL
- **Risk:** Production URL exposed
- **Fix:** Use configuration with environment-specific fallback
- **Impact:** Lines 26-38 need refactoring

---

#### 3️⃣ File: `Properties/launchSettings.json`
```json
9  | "applicationUrl": "http://localhost:5056",  ❌ CHANGE TO HTTPS
```
- **Issue:** HTTP instead of HTTPS
- **Risk:** Development using unencrypted connection
- **Fix:** Change all profiles to HTTPS, remove HTTP profile
- **Impact:** Lines 1-25 need update

---

### MEDIUM PRIORITY 🟡

#### 4️⃣ File: `Services/AppState.cs` - Missing Session Timeout
```csharp
// MISSING - Add these fields and methods:
private const int SESSION_TIMEOUT_MINUTES = 15;  ❌ ADD
private DateTime _lastActivityTime;               ❌ ADD

public void UpdateActivityTime() { }              ❌ ADD
public bool IsSessionExpired() { }                ❌ ADD
```
- **Issue:** No automatic session timeout
- **Risk:** Unattended devices remain logged in
- **Fix:** Add session management to AppState
- **Impact:** ~30 lines to add

---

#### 5️⃣ File: `Services/AppState.cs` - Missing Photo Size Limit
```csharp
// In AddPhoto method - needs size validation:
public void AddPhoto(string worksiteId, string itemId, string imageData)
{
    // ❌ MISSING: Size validation
    if (imageData.Length > MAX_PHOTO_SIZE_BYTES)
        throw new InvalidOperationException("Photo too large");
    
    // ... rest of method
}
```
- **Issue:** No file size limit validation
- **Risk:** Memory exhaustion, DoS attack
- **Fix:** Add 5MB size limit check
- **Impact:** ~5 lines to add

---

#### 6️⃣ File: `wwwroot/appsettings.json` - Environment Config
```json
// MISSING - Create new files:
appsettings.Development.json    ❌ CREATE
appsettings.Production.json     ❌ CREATE
appsettings.Staging.json        ❌ CREATE (optional)
```
- **Issue:** Only one config file for all environments
- **Risk:** Configuration mismatch between environments
- **Fix:** Create environment-specific configs
- **Impact:** 3 new files, ~100 lines total

---

### LOW PRIORITY 🟢

#### 7️⃣ File: `Services/MapsService.cs`
```csharp
40 | Console.WriteLine($"Error opening maps: {ex.Message}");  ⚠️ CHANGE
...
61 | Console.WriteLine($"Error opening maps: {ex.Message}");  ⚠️ CHANGE
```
- **Issue:** Using Console.WriteLine instead of Debug.WriteLine
- **Risk:** Console output in production
- **Fix:** Change to System.Diagnostics.Debug.WriteLine
- **Impact:** 2 lines to change

---

#### 8️⃣ File: `Services/ConfigurationService.cs`
```csharp
18 | new() { Id = "1", Name = "Jan Pieters", ... },    ⚠️ USE GENERIC NAMES
19 | new() { Id = "2", Name = "Marc Dubois", ... },    ⚠️ USE GENERIC NAMES
20 | new() { Id = "3", Name = "Lisa Claeys", ... },    ⚠️ USE GENERIC NAMES
21 | new() { Id = "4", Name = "Tom Vandenberghe", ...},⚠️ USE GENERIC NAMES
```
- **Issue:** Real-looking names in test data
- **Risk:** Inadvertent exposure of names
- **Fix:** Use generic "Test User 1", "Test User 2", etc.
- **Impact:** 4 lines to change

---

#### 9️⃣ File: `Services/ConfigurationService.cs`
```csharp
14 | // TODO: Migraten naar backend OData endpoint als beschikbaar  ⚠️ MOVE TO ISSUES
26 | // TODO: Migraten naar backend OData endpoint als beschikbaar  ⚠️ MOVE TO ISSUES
```
- **Issue:** TODO comments in code
- **Risk:** Can be lost, not tracked
- **Fix:** Create GitHub Issues, remove comments
- **Impact:** 2 comments to remove

---

## 🎯 Priority Matrix

```
┌────────────────────────────────────────────────┐
│  RISK vs EFFORT MATRIX                         │
├────────────────────────────────────────────────┤
│                                                 │
│  HIGH RISK  │   5,6,8,9                       │
│  LOW RISK   │   7  ↓                          │
│  ────────────────────────────────┐             │
│  QUICK FIXES  MEDIUM FIXES  COMPLEX│           │
│     1,2,3      4,5,6,7       8,9  │           │
│                                                 │
└────────────────────────────────────────────────┘

Legend:
1 = AppConstants hardcoded URL (HIGH/QUICK)
2 = AuthService fallback URL (HIGH/QUICK)
3 = launchSettings HTTP (HIGH/QUICK)
4 = Session timeout (MEDIUM/MEDIUM)
5 = Photo size limit (MEDIUM/QUICK)
6 = Environment config (MEDIUM/MEDIUM)
7 = Console.WriteLine (LOW/QUICK)
8 = Test data names (LOW/QUICK)
9 = TODO comments (LOW/QUICK)
```

---

## 📊 Impact Assessment

### Lines of Code Impact

| Issue | Type | Add | Modify | Delete | Total |
|-------|------|-----|--------|--------|-------|
| 1 | Hardcoded URL | 0 | 0 | 1 | -1 |
| 2 | Fallback URL | 8 | 4 | 1 | +11 |
| 3 | HTTPS | 0 | 16 | 1 | +15 |
| 4 | Session timeout | 30 | 0 | 0 | +30 |
| 5 | Photo size | 5 | 0 | 0 | +5 |
| 6 | Env config | 100 | 5 | 0 | +105 |
| 7 | Logging | 0 | 2 | 0 | +2 |
| 8 | Test names | 0 | 4 | 0 | +4 |
| 9 | TODOs | 0 | 0 | 2 | -2 |
| | **TOTAL** | **143** | **31** | **5** | **+169** |

---

## ⏱️ Fix Time Estimates

| Issue | Priority | Type | Effort | Time |
|-------|----------|------|--------|------|
| 1 | HIGH | Delete | Trivial | 5 min |
| 2 | HIGH | Refactor | Simple | 15 min |
| 3 | HIGH | Update | Simple | 10 min |
| 4 | MEDIUM | Feature | Medium | 2 hrs |
| 5 | MEDIUM | Feature | Simple | 30 min |
| 6 | MEDIUM | Config | Medium | 1 hr |
| 7 | LOW | Fix | Trivial | 5 min |
| 8 | LOW | Fix | Trivial | 5 min |
| 9 | LOW | Cleanup | Trivial | 5 min |
| | | | **TOTAL** | **4.5 hrs** |

---

## 🔍 File Dependency Graph

```
┌─────────────────────┐
│  launchSettings.json │  (Configure dev environment)
└──────────────┬──────┘
               │
               ▼
    ┌──────────────────────┐
    │ appsettings.json     │  (Load base config)
    │ (+ Dev/Prod versions)│
    └──────────┬───────────┘
               │
        ┌──────┴──────────────┬──────────────┬─────────────┐
        ▼                     ▼              ▼             ▼
    ┌────────────┐    ┌──────────────┐  ┌─────────────┐  ┌──────────┐
    │ AppState   │    │ AuthService  │  │ ODataService│  │ MapsService│
    │(+timeout   │    │(+Config-based│  │ (✓ Good)    │  │(+Logging)│
    │ +photo sz) │    │  URL)        │  └─────────────┘  └──────────┘
    └────────────┘    └──────────────┘
               ▲
               │
    ┌──────────┴───────────┐
    ▼                      ▼
┌─────────────┐    ┌──────────────────┐
│AppConstants │    │ConfigurationSvc  │
│(-BASE_URL)  │    │(+Generic names)  │
└─────────────┘    └──────────────────┘
```

---

## ✅ Verification Checklist

After implementing all fixes:

- [ ] Issue #1: BASE_URL removed from AppConstants
- [ ] Issue #2: AuthService uses config-based URL
- [ ] Issue #3: launchSettings uses HTTPS only
- [ ] Issue #4: Session timeout implemented (15 min)
- [ ] Issue #5: Photo size limit enforced (5 MB)
- [ ] Issue #6: Environment-specific configs created
- [ ] Issue #7: Console.WriteLine changed to Debug.WriteLine
- [ ] Issue #8: Test data names are generic
- [ ] Issue #9: TODO comments moved to GitHub Issues

---

## 🎯 Success Criteria

✅ All 9 issues tracked  
✅ HIGH priority fixed within 1 week  
✅ MEDIUM priority fixed within 1 sprint  
✅ LOW priority fixed before release  
✅ No regressions in functionality  
✅ All tests passing  
✅ Code review approved  
✅ Ready for production deployment  

---

## 📞 Questions?

Refer to the appropriate document:
- **Quick fixes:** SECURITY_FIXES_QUICK_REFERENCE.md
- **Detailed analysis:** SECURITY_AUDIT_REPORT.md
- **Executive summary:** SECURITY_AUDIT_SUMMARY.md

