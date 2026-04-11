# JoRPA Blazor Application - TODO Summary

## Overview
This document lists all identified incomplete implementations and items requiring attention across the JoRPA Blazor WebAssembly application.

---

## CRITICAL ISSUES (Priority 1)

### 1. SiteService.cs - SEVERE CODE QUALITY ISSUE
- **File**: `JoRPA.Blazor/Services/SiteService.cs`
- **Issue**: Code formatting is completely broken with duplicate methods, misaligned braces, and unintelligible structure
- **Impact**: Service is likely non-functional
- **Action Required**: Complete refactoring and rewrite needed
- **Tasks**:
  - Fix all code formatting issues
  - Remove duplicate GetAllAsync and GetByIdAsync methods
  - Implement proper ReviewService dependency injection
  - Add proper error handling
  - Clean up debug output

### 2. Home.razor - Keypad Layout Bug
- **File**: `JoRPA.Blazor/Pages/Home.razor`
- **Issue**: 
  - Numeric keypad is missing button for "5"
  - Layout is illogical (currently: 1-2-3, 4-?-6, 7-8-9, C-0-⌫)
  - Should be: 1-2-3, 4-5-6, 7-8-9, C-0-⌫
  - Button 0 is duplicated (appears at position 5 and at position 10)
- **Impact**: Users cannot enter PIN with digit 5
- **Action Required**: Fix numpad layout

### 3. AuthService.cs - Debug Output and Test Mode
- **File**: `JoRPA.Blazor/Services/AuthService.cs`
- **Issues**:
  - Extensive debug output (System.Diagnostics.Debug.WriteLine) that must be removed before production
  - Local PIN verification for admin user should be removed or moved to test-only code
  - Admin PIN is hardcoded and exposed in comments
- **Action Required**:
  - Remove all debug output after testing
  - Implement proper production/debug conditional compilation
  - Move test-only code to separate test class or conditional debug section

---

## HIGH PRIORITY ISSUES (Priority 2)

### 4. JavaScript Interop - Incomplete Implementation
- **Files**:
  - `JoRPA.Blazor/Components/CameraCapture.razor`
  - `JoRPA.Blazor/Components/SignaturePad.razor`
- **Issues**:
  - JavaScript libraries for camera and signature functionality not fully implemented
  - Missing wwwroot/js/camera.js with CameraInterop functions
  - Missing wwwroot/js/signature.js with SignaturePad functions
- **Required Functions**:
  - **Camera**: takePhoto, captureFrame, stopCamera with proper error handling
  - **Signature**: initializeCanvas, startDrawing, draw, endDrawing, clear, getSignatureData
- **Action Required**: Implement complete JavaScript libraries

### 5. MapsService.cs - Error Handling
- **File**: `JoRPA.Blazor/Services/MapsService.cs`
- **Issues**:
  - Error handling only logs to console
  - Users get no feedback if Google Maps fails to open
  - Should use ErrorService for proper error notification
- **Action Required**: Integrate with ErrorService for error notifications

### 6. Dashboard.razor - Incomplete Date Filters
- **File**: `JoRPA.Blazor/Pages/Dashboard.razor`
- **Issues**:
  - Date-based filters ("Today", "Tomorrow", "Upcoming") are localized but not implemented
  - Filter UI shows "All" and "Recent" but no actual filtering logic
  - No worksite date model to support date-based filtering
- **Action Required**: 
  - Implement date filtering logic
  - Add worksite date field to support filtering

### 7. AppState.cs - Worksite Data Derivation
- **File**: `JoRPA.Blazor/Services/AppState.cs`
- **Issues**:
  - Worksites should be derived from Sites and Productions via join-logic
  - Currently using in-memory hardcoded or seed data
  - No proper mapping from API entities to Worksite model
- **Action Required**:
  - Implement proper worksite derivation from Sites and Productions
  - Add mapping logic for API data to UI models

---

## MEDIUM PRIORITY ISSUES (Priority 3)

### 8. Configuration Service - Hardcoded Data
- **File**: `JoRPA.Blazor/Services/ConfigurationService.cs`
- **Issues**:
  - Users are hardcoded (should come from UserService/API)
  - Articles are hardcoded (should come from ArticleService/API)
  - Backend doesn't have /OData/Users and /OData/Articles endpoints yet
- **Action Required**:
  - Migrate to API endpoints once backend implements them
  - Keep ConfigurationService for fallback/offline support

### 9. UserService.cs - Backend Integration
- **File**: `JoRPA.Blazor/Services/UserService.cs`
- **Issues**:
  - Currently relies on ConfigurationService hardcoded data
  - Should fully integrate with backend /OData/Users endpoint
  - Authentication flow incomplete
- **Action Required**: Full implementation of user data retrieval from backend

### 10. ArticleService.cs - Backend Integration
- **File**: `JoRPA.Blazor/Services/ArticleService.cs`
- **Issues**:
  - Currently relies on ConfigurationService hardcoded data
  - Should fully integrate with backend /OData/Articles endpoint
- **Action Required**: Full implementation of article data retrieval from backend

### 11. Dashboard.razor - Loading State Text
- **File**: `JoRPA.Blazor/Pages/Dashboard.razor`
- **Issues**:
  - References `L10n.GetString("Dashboard.Loading")` which doesn't exist in LocalizationService
  - Will return the key itself instead of translated text
- **Action Required**: Add missing localization keys

---

## LOW PRIORITY ISSUES (Priority 4)

### 12. General Error Handling
- **Issues**:
  - Some services still use Console.WriteLine for errors
  - Inconsistent error reporting patterns
  - Some error paths don't notify users
- **Action Required**: Standardize all error handling through ErrorService

### 13. Code Documentation
- **Issues**:
  - Some complex methods lack XML documentation
  - Some logic requires better inline comments
- **Action Required**: Add comprehensive documentation

---

## FEATURES NOT YET IMPLEMENTED

### 14. WorksiteDetail.razor - Tab "Reviews"
- **Issue**: Reviews tab exists but functionality not implemented
- **Action Required**: Implement reviews display and management

### 15. Attendance Tracking
- **Issue**: Arrival/Departure time registration UI exists but backend integration incomplete
- **Action Required**: Complete backend integration for attendance tracking

### 16. Offline Support
- **Issue**: Offline page exists but sync mechanism not implemented
- **Action Required**: Implement local storage sync and data reconciliation

### 17. Print Functionality
- **Issue**: Report page mentions print-friendly layout but print CSS not implemented
- **Action Required**: Implement print-friendly styles and print functionality

---

## TESTING

### 18. Test Files - Compilation Errors
- **Files**: 
  - `JoRPA.Blazor.Tests/Services/LoadingServiceTests.cs`
  - `JoRPA.Blazor.Tests/Services/NotificationServiceTests.cs`
- **Issues**:
  - LoadingServiceTests line 181: Cannot assign void to implicitly-typed variable
  - NotificationServiceTests line 119: Cannot convert lambda to Notification type
- **Action Required**: Fix test compilation errors

---

## SECURITY CONCERNS

### 19. PIN Storage
- **Issue**: Admin PIN hash is hardcoded in code
- **Action Required**: Move test credentials to secure configuration

### 20. API URL Configuration
- **Issue**: API base URL uses hardcoded fallback in AuthService
- **Action Required**: Ensure proper configuration through appsettings.json

### 21. Debug Information
- **Issue**: Extensive debug output throughout application
- **Action Required**: Remove debug output before production deployment

---

## PERFORMANCE & OPTIMIZATION

### 22. Cache Management
- **Issue**: AppState uses manual locking - consider if ConcurrentDictionary would be better
- **Action Required**: Review for potential performance improvements

### 23. Photo Size Validation
- **Issue**: 5MB limit hardcoded in AppState
- **Action Required**: Make configurable through settings

---

## API Integration

### 24. Backend API Endpoints Status
- **Implemented**:
  - /api/auth/register-pin ✓
  - /api/auth/verify-pin ✓
  - /OData/Sites ✓
  - /OData/Productions ✓
  - /OData/Teams ✓
  - /OData/Reviews ✓
  - /OData/Requests ✓
  - /OData/Planning ✓

- **Not Yet Implemented**:
  - /OData/Users (using fallback configuration)
  - /OData/Articles (using fallback configuration)
  - /api/worksite/* (various worksite-specific endpoints)

---

## SUMMARY STATISTICS

| Priority | Count | Description |
|----------|-------|-------------|
| Critical | 3 | Must fix before release |
| High | 5 | Should fix soon |
| Medium | 4 | Should implement |
| Low | 3 | Nice to have |
| Features | 4 | Future implementation |
| Testing | 1 | Test fixes needed |
| Security | 3 | Security hardening |
| Performance | 2 | Optimization |
| **Total** | **25** | **Items identified** |

---

## Implementation Plan

### Phase 1 (Immediate - Week 1)
1. Fix SiteService.cs critical code issues
2. Fix Home.razor keypad layout
3. Remove/secure hardcoded credentials
4. Fix test compilation errors

### Phase 2 (Short-term - Week 2-3)
1. Implement JavaScript interop libraries
2. Implement date-based dashboard filters
3. Fix MapsService error handling
4. Integrate UserService with backend

### Phase 3 (Medium-term - Week 4-6)
1. Implement worksite data derivation
2. Complete offline support
3. Implement print functionality
4. Add all missing localization keys

### Phase 4 (Long-term - Week 6+)
1. Performance optimization
2. Comprehensive documentation
3. Additional security hardening
4. Extended testing coverage


