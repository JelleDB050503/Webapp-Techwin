# JWT Implementation - Testing Checklist

**Date**: May 7, 2026  
**Project**: JoRPA.Blazor  
**Status**: ✅ Build Complete (0 Errors, 0 Warnings)

---

## Pre-Testing Verification

- [x] **Build Status**: ✅ SUCCESS
- [x] **Compilation Errors**: 0
- [x] **Compilation Warnings**: 0
- [x] **All services registered**: ✅ DI container configured
- [x] **Home.razor updated**: ✅ Username/Password form ready
- [x] **AuthService updated**: ✅ LogOnAsync() implemented
- [x] **JwtTokenManager added**: ✅ Token lifecycle managed
- [x] **HttpClientWrapper updated**: ✅ JWT injection ready

---

## Test Phase 1: Build & Environment

### Build Verification
```bash
cd "C:\Users\JelleDeBaerdemaeker\source\repos\JoRPA.Blazor"
dotnet build --configuration Debug
```

**Expected Result**: 
- ✓ Build succeeded
- ✓ 0 errors
- ✓ 0 warnings
- ✓ Output: bin/Debug/net9.0/JoRPA.Blazor.dll

**Status**: [ ] Pass [ ] Fail

### Configuration Check
**File**: `appsettings.json`

Required settings present:
- [ ] `ApiSettings:BaseUrl` = "http://localhost:8000"
- [ ] `ApiSettings:ODataRoot` = "OData"
- [ ] `JwtSettings:TokenEndpoint` configured
- [ ] `JwtSettings:RefreshThresholdSeconds` = 60

**Status**: [ ] Pass [ ] Fail

---

## Test Phase 2: Application Startup

### Start Application
```bash
dotnet run
```

**Expected Result**:
- ✓ Application starts without errors
- ✓ Blazor output generated
- ✓ Navigate to http://localhost:5000

**Actual Result**: [ ] Pass [ ] Fail [ ] Error: ___________

### Home Page Loads
**URL**: http://localhost:5000/

**Expected Elements**:
- [ ] Login form visible
- [ ] Username input field
- [ ] Password input field
- [ ] "Aanmelden" button
- [ ] Language selectors (EN, FR, NL)
- [ ] No JavaScript errors in console

**Actual Result**: [ ] Pass [ ] Fail [ ] Error: ___________

---

## Test Phase 3: UI Interaction

### Language Selection
**Action**: Click each flag button

**Expected Result**:
- [ ] English flag → UI text in English
- [ ] French flag → UI text in French
- [ ] Dutch flag → UI text in Dutch (default)

**Actual Result**: [ ] Pass [ ] Fail

### Form Validation
**Action**: Click "Aanmelden" with empty fields

**Expected Result**:
- [ ] Error message: "Gebruikersnaam en wachtwoord zijn verplicht"
- [ ] Form remains on page
- [ ] Button re-enabled

**Actual Result**: [ ] Pass [ ] Fail

### Form Input
**Action**: Enter test username and password

**Expected Behavior**:
- [ ] Username input accepts text
- [ ] Password input masks characters
- [ ] Form inputs enabled

**Actual Result**: [ ] Pass [ ] Fail

---

## Test Phase 4: Authentication - Valid Credentials

### Test Case: Valid Login
**Username**: `test_user` (or valid test account from backend)  
**Password**: `Test@123` (or valid test password)

**Action**: 
1. Enter username
2. Enter password  
3. Click "Aanmelden"

**Expected Result** (Immediate):
- [ ] Loading spinner appears
- [ ] Button becomes disabled
- [ ] Form fields become disabled

**Expected Result** (After response):
- [ ] Loading state clears
- [ ] Page redirects to `/dashboard`
- [ ] Dashboard page loads
- [ ] No 401 errors in console

**Network Check** (DevTools → Network):
- [ ] Request to `/api/Authenticate/LogOn` with `application/json`
- [ ] Response status: 200 OK
- [ ] Response includes: `jwtToken`, `userName`, `email`

**Console Check** (DevTools → Console):
- [ ] No JavaScript errors (red X)
- [ ] May see debug messages from Home.razor `[Login] ✓ User logged in: test_user`

**Actual Result**: [ ] Pass [ ] Fail [ ] Error: ___________

**If FAIL**: Debug information:
- HTTP Status: ___________
- Response Body: ___________
- Console Error: ___________

---

## Test Phase 5: Authentication - Invalid Credentials

### Test Case: Wrong Password
**Username**: `test_user`  
**Password**: `WrongPassword123`

**Action**:
1. Enter username
2. Enter password
3. Click "Aanmelden"

**Expected Result**:
- [ ] Error message appears: "Aanmelding mislukt. Controleer uw gebruikersnaam en wachtwoord."
- [ ] Form remains on page (no redirect)
- [ ] Form re-enabled for next attempt
- [ ] Username/password fields retain values

**Network Check**:
- [ ] Request sent to `/api/Authenticate/LogOn`
- [ ] Response status: 401 or 400 (failure)

**Actual Result**: [ ] Pass [ ] Fail [ ] Error: ___________

### Test Case: Non-existent User
**Username**: `nonexistent_user_12345`  
**Password**: `AnyPassword123`

**Action**: Same as above

**Expected Result**: Same as above (identical error handling)

**Actual Result**: [ ] Pass [ ] Fail

---

## Test Phase 6: JWT Token Injection

### Verify Authorization Header

**Prerequisites**: Must be logged in

**Steps**:
1. Open DevTools (F12)
2. Go to Network tab
3. Click on any OData request (e.g., Sites, Productions)
4. Look for `Authorization` header

**Expected Result**:
- [ ] Header present: `Authorization: Bearer eyJhbGciOiJIUzI1NiIs...`
- [ ] Bearer token format correct
- [ ] Token is non-empty string

**Actual Result**: [ ] Pass [ ] Fail

**If FAIL**: Missing authorization?
- Token value: ___________
- Header format: ___________

### Test Multiple Requests
**Action**: Navigate through different pages that load data

**Expected Result**:
- [ ] Every OData request includes Authorization header
- [ ] Same token used for all requests (until refresh)
- [ ] No 401 Unauthorized responses

**Actual Result**: [ ] Pass [ ] Fail

---

## Test Phase 7: Token Refresh (Optional - Long-running)

### Setup: Create Scenario for Token Refresh

**Precondition**: Token refresh threshold = 60 seconds  
Tokens expire after 15 minutes (900 seconds)

**Manual Test Approach**:
1. Note current time: __:__:__ 
2. Successfully login
3. Make initial request (should include token)
4. Wait until expiration is near (theoretically wait 14 minutes 59 seconds)
5. Make another request
6. Check that new token was obtained

**Quick Test** (if backend supports):
1. Can modify JwtSettings:RefreshThresholdSeconds to lower value temporarily
2. Or simulate by inspecting token refresh calls in debug output

**Expected Result**:
- [ ] HttpClientWrapper detects token near expiration
- [ ] `RefreshTokenViaEndpointAsync()` called automatically
- [ ] New JWT token obtained
- [ ] No 401 errors
- [ ] User session continues seamlessly

**DevTools Check**:
- [ ] Additional POST to `/api/Authenticate/RefreshToken`
- [ ] Response includes new `jwtToken`

**Debug Output**:
- [ ] See `[JWT] Token vernieuwen via...`
- [ ] See `[JWT] ✓ Token succesvol vernieuwd`

**Actual Result**: [ ] Pass [ ] Fail [ ] Not Tested

**Notes**: ___________________________________________________________

---

## Test Phase 8: API Data Requests

### Dashboard Data Loading

**Prerequisites**: Must be logged in on Dashboard

**Expected Behavior**:
- [ ] Sites load and display
- [ ] Reviews load and display
- [ ] No 401 Unauthorized errors
- [ ] No 403 Forbidden errors
- [ ] Data displayed correctly

**Network Requests Expected**:
- [ ] GET /OData/Sites (with Authorization header)
- [ ] GET /OData/Reviews (with Authorization header)
- [ ] Other entity queries as needed

**Actual Result**: [ ] Pass [ ] Fail [ ] Error: ___________

### Language-Specific Requests (Optional)
**If langageId parameter is being used**:

**Expected**:
- [ ] OData requests include `?languageId=X` parameter
- [ ] Correct language data returned
- [ ] UI updates reflect language selection

**Actual Result**: [ ] Pass [ ] Fail [ ] Not Implemented

---

## Test Phase 9: Error Handling

### Network Error Simulation
**Action**: Disconnect internet, try API request

**Expected Result**:
- [ ] Error notification appears
- [ ] No application crash
- [ ] Graceful error message displayed

**Actual Result**: [ ] Pass [ ] Fail

### Invalid Token Scenario
**Action**: (Manual) Delete token in browser storage, make request

**Expected Result**:
- [ ] 401 Unauthorized handled gracefully
- [ ] User redirected to login page
- [ ] Clear error message shown

**Actual Result**: [ ] Pass [ ] Fail

### Server Timeout
**Action**: Simulate with slow/unresponsive backend

**Expected Result**:
- [ ] Request times out
- [ ] User-friendly error message
- [ ] Application remains responsive

**Actual Result**: [ ] Pass [ ] Fail

---

## Test Phase 10: Session Management

### Logout Functionality (if implemented)
**Action**: Click logout/exit

**Expected Result**:
- [ ] Token is revoked (POST to `/api/Authenticate/RevokeToken`)
- [ ] User object cleared from AppState
- [ ] Redirect to home page
- [ ] Cannot access dashboard without re-login

**Actual Result**: [ ] Pass [ ] Fail [ ] Feature Not Implemented

### Session Timeout (15 minutes inactivity)
**Precondition**: AppState has SESSION_TIMEOUT_MINUTES = 15

**Action**: Leave app idle for 15 minutes

**Expected Result** (Should see):
- [ ] No automatic logout yet (token still valid)
- [ ] Activity timeout would require explicit check

**Actual Result**: [ ] Pass [ ] Fail [ ] Not Tested

---

## Test Phase 11: Multi-User Scenario

### Test User 1 Login
**Username**: `user1`

**Expected**: Login successful, sees user1 data

**Actual Result**: [ ] Pass [ ] Fail

### Logout User 1 → Login User 2
**Username**: `user2`

**Expected**:
- [ ] User1 session cleared
- [ ] Token refreshed
- [ ] User2 sees their own data
- [ ] No cross-user data contamination

**Actual Result**: [ ] Pass [ ] Fail

---

## Test Phase 12: Browser DevTools Verification

### Console (F12 → Console Tab)
**Expected**:
- [ ] No red errors
- [ ] Debug messages from services
- [ ] Sample: `[Login] ✓ User logged in: ...`

**Issues Found**: ___________________________________________________________

**Result**: [ ] Pass [ ] Fail

### Network (F12 → Network Tab)
**Expected**:
- [ ] All requests have Authorization header
- [ ] Token format: `Bearer eyJ...`
- [ ] No 401/403 errors for authenticated endpoints
- [ ] 200/201 status codes for successful requests

**Issues Found**: ___________________________________________________________

**Result**: [ ] Pass [ ] Fail

### Storage (F12 → Application/Storage)
**Expected** (Blazor Local Storage - if used):
- [ ] Check for JWT token keys
- [ ] Verify token is stored securely

**Issues Found**: ___________________________________________________________

**Result**: [ ] Pass [ ] Fail [ ] Not Applicable

---

## Test Phase 13: Performance Checks

### Load Time
- [ ] Home page loads in < 2 seconds
- [ ] Dashboard loads in < 3 seconds (after login)
- [ ] OData queries return in < 2 seconds

### API Request Count
- [ ] No excessive API calls
- [ ] Token refresh only happens when needed
- [ ] No duplicate requests

**Actual Results**: ___________________________________________________________

---

## Summary Scorecard

| Test Phase | Status | Pass/Fail |
|-----------|--------|-----------|
| Build & Environment | [ ] | [ ] / [ ] |
| Application Startup | [ ] | [ ] / [ ] |
| UI Interaction | [ ] | [ ] / [ ] |
| Valid Login | [ ] | [ ] / [ ] |
| Invalid Login | [ ] | [ ] / [ ] |
| JWT Injection | [ ] | [ ] / [ ] |
| Token Refresh | [ ] | [ ] / [ ] |
| API Requests | [ ] | [ ] / [ ] |
| Error Handling | [ ] | [ ] / [ ] |
| Session Management | [ ] | [ ] / [ ] |
| Multi-User | [ ] | [ ] / [ ] |
| DevTools Check | [ ] | [ ] / [ ] |
| Performance | [ ] | [ ] / [ ] |

---

## Issues Found

### Critical Issues
1. ___________________________________________________________
   - **Impact**: _________________________________________________________
   - **Fix**: _________________________________________________________

2. ___________________________________________________________

### Medium Issues
1. ___________________________________________________________

### Minor Issues / Observations
1. ___________________________________________________________

---

## Sign-Off

**Tested By**: ___________________________  
**Date**: ___________________________  
**Overall Result**: 
- [ ] ✅ ALL TESTS PASSED - Ready for Production
- [ ] ⚠️ SOME TESTS FAILED - Needs Review
- [ ] ❌ CRITICAL FAILURES - Do Not Deploy

**Notes**: ___________________________________________________________

**Next Steps**: ___________________________________________________________

