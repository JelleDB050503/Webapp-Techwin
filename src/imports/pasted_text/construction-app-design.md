Design a modern tablet-friendly web application UI for a construction site registration system.

The application is used by construction workers installing windows and doors on construction sites. The goal of the app is to allow workers to register what happens on a construction site (placements, photos, remarks, materials, and customer signatures).

The application is built in Blazor and must be simple to use on tablets with large buttons and minimal steps.

Main design style:
- clean professional dashboard
- optimized for tablets
- large touch friendly buttons
- simple navigation
- swipe navigation between sections
- modern UI similar to field service apps

Create the following screens:

1. Login Screen
- User selection list
- Option to login with PIN code or username/password
- Numeric keypad for PIN
- Remember device option

2. Role Selection Screen
- Tile-based layout
- Roles such as:
  - Installer
  - Team leader
  - Backoffice

3. Dashboard / Worksite Overview
- List of assigned worksites
- Filters: Today / Tomorrow / Upcoming
- Worksite card showing:
  - Address
  - Contact person
  - Project type (New project / Renovation / Inspection)
  - Status

4. Worksite Detail Page
- Address with map integration
- Contact information
- Crew members on site
- List of items to install (windows/doors)
- Tabs:
  - Installation items
  - Notes
  - Materials
  - Follow-up actions

5. Installation Items Screen
- List of windows or doors to install
- Filter by floor
- Each item shows:
  - Item type
  - Quantity
  - Installation status

6. Item Registration Screen
- Mark item as installed
- Add installation remark
- Upload photos
- Add follow-up issue
- Select floor or location

7. Photo Upload Screen
- Camera capture button
- Photo preview
- Add description

8. Materials Registration Screen
- Add extra materials used
- Article selection
- Quantity input
- Price automatically linked to article

9. Notes / Follow-up Screen
- Add remarks
- Assign task to project leader
- Create follow-up actions

10. Customer Signature Screen
- Signature pad
- Customer name field
- Confirm installation

11. Worksite Report Screen
- Summary of:
  - installed items
  - photos
  - remarks
  - materials used
- Generate PDF report
- Customer signature confirmation

Extra functionality to visually include:
- barcode scan button
- GPS location indicator
- camera icon
- swipe gestures for navigation

Design components for:
- cards
- lists
- tab navigation
- large action buttons

Make the interface clean, minimal and optimized for field workers using tablets on construction sites.