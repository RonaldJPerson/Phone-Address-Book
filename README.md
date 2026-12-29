# Phone Address Book

A Windows Forms contact-management application written in C# for .NET Framework 4.8. It demonstrates basic contact creation, search, deletion, validation, and local XML persistence.

## Requirements

- Windows
- Visual Studio with the .NET Framework 4.8 developer pack, or MSBuild with the .NET Framework 4.8 targeting pack

Open `Assignment 4.2.sln` in Visual Studio and build the solution, or run `msbuild "Assignment 4.2.sln" /p:Configuration=Release` from a Developer Command Prompt.

## Use

- Add a contact with a first name, last name, and mobile number. Work number and address are optional.
- Phone numbers are stored as text, so leading zeros and formatting such as `+1 (555) 010-0101` are retained.
- Search is case-insensitive and matches partial first names, last names, phone numbers, and addresses. Searches can return multiple matching contacts.
- Select a row in the contact list to delete it. Deletion requires confirmation.

Example data (fictional): Ada Example, mobile `+1 (555) 010-0101`.

## Data and privacy

Contacts are stored locally at `%LOCALAPPDATA%\PhoneAddressBook\contacts.xml`. The app does not ship with sample or real contact records. If the file is absent, the address book starts empty. If it is unreadable or malformed, the app displays a warning and starts empty instead of crashing. A later successful save replaces the saved file.

## Images

The repository includes several image assets used in the original project. No license or attribution information for those assets is present in the repository. Their reuse and redistribution rights have not been verified; confirm the applicable licenses and add attribution before redistributing the assets.

## Tests

There is currently no automated test project or test runner configured in the solution.
