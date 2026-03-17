# Azure Logic App Integration with .NET

## Overview

This project demonstrates how a **.NET application integrates with Azure Logic Apps** to automate a workflow.

When a request is submitted from the .NET application, the **Azure Logic App**:

1. Stores the request details in **Azure SQL Database**
2. Sends an **email notification**

---

## Workflow

```
.NET Application
      │
      ▼
Azure Logic App (HTTP Trigger)
      │
      ▼
Insert data into SQL Table
      │
      ▼
Send Email Notification
```

---

## Database Table

The application stores data in the **SpookyRequests** table.

```sql
CREATE TABLE [dbo].[SpookyRequests](
   [Id] NVARCHAR(450) NOT NULL,
   [Name] NVARCHAR(MAX) NOT NULL,
   [Email] NVARCHAR(MAX) NOT NULL,
   [Phone] NVARCHAR(MAX) NOT NULL,
   CONSTRAINT [PK_SalesRequests] PRIMARY KEY CLUSTERED ([Id] ASC)
)
```

---

## Sample Request

The .NET application sends data to the Logic App using an HTTP POST request.

```json
{
  "id": "123",
  "name": "John Doe",
  "email": "john@example.com",
  "phone": "9876543210"
}
```

---

## Setup

1. Create the **SpookyRequests table** in Azure SQL.
2. Create an **Azure Logic App** with:

   * HTTP Trigger
   * Insert Row (SQL)
   * Send Email
3. Update the Logic App URL in the .NET application.
4. Run the application.

---

## Result

✔ Request stored in **Azure SQL Database**
✔ **Email notification** sent automatically

<img src="design.png" width="600"/>

<img src="logic app flow.png" width="600"/>

Azure Logic App File Processing Pipeline (.NET + Blob + Dropbox)
The system automatically uploads, categorizes, processes, and distributes files based on their type.
<img src="image.png" width="600"/>
