# Azure Blob Storage Index Tags

View, manage, and search for files in Azure Storage using tags. This connector lets you add tags to your files and find them quickly using tag-based searches.

## Publisher

Ian Tweedie

## What You Need

Before you start, make sure you have:

* An Azure subscription
* An Azure Storage Account with files in it
* Permission to create app registrations in Azure AD
* Your storage account name (you can find this in the Azure Portal)

## What This Connector Does

This connector lets you work with tags on your Azure Storage files:

### Get Tags from a File
See all the tags attached to a specific file.

**You need to provide:**
- Container name (the folder where your file is stored)
- File name (the name of your file)

## How to Set This Up

### Step 1: Create an App in Azure (5 minutes)

1. Go to the [Azure Portal](https://portal.azure.com)
2. Click **Azure Active Directory** in the left menu
3. Click **App registrations**
4. Click **+ New registration**
5. Fill in:
   - **Name**: Type `Blob Tags Connector` (or any name you like)
6. Click **Register**
7. **IMPORTANT**: Copy the **Application (client) ID** and **Client Secret** - save it somewhere, you'll need it later!

### Step 2: Give Your App Permission to Access Storage (2 minutes)

Still in your app registration:

1. Click **API permissions** in the left menu.
2. Click **+ Add a permission**.
3. Click the **APIs my organization uses** tab.
4. Search for and select **Azure Storage**.
5. Click **Delegated permissions**.
6. Check the box next to **user_impersonation**.
7. Click **Add permissions**.
8. If you see a button that says "Grant admin consent", click it (if not, that's okay).

### Step 3: Give Your App Access to Your Storage Account (3 minutes)

Now you need to give your app permission to work with your storage account:

1. Go back to the Azure Portal home
2. Find and click on your **Storage Account**
3. Click **Access Control (IAM)** in the left menu
4. Click **+ Add** at the top, then **Add role assignment**

**Add the first role:**
5. In the "Role" tab, search for and select **Reader**
6. Click **Next**
7. Click **+ Select members**
8. Search for your app name (`Blob Tags Connector`)
9. Click on it, then click **Select**
10. Click **Review + assign** twice

**Repeat steps 4-10 two more times for these roles:**
- **Storage Blob Data Owner**
- **Storage Blob Data Reader**

Your app now has all the permissions it needs!

### Step 4: Update the Connector File (1 minute)

1. Open the `apiProperties.json` file in this folder
2. Find the line that says `"clientId": "YOUR_CLIENT_ID"`
3. Replace `YOUR_CLIENT_ID` with the Application (client) ID you copied in Step 1
4. Save the file

### Step 5: Import the Connector to Power Platform (3 minutes)

1. Go to [Power Automate](https://make.powerautomate.com)
2. Make sure you're in the right environment (check the top-right)
3. Click **Data** in the left menu, then **Custom connectors**
4. Click **+ New custom connector** at the top
5. Choose **Import an OpenAPI file**
6. Click **Import**, find and select the `apiDefinition.swagger.json` file from this folder
7. Click **Continue**

The connector wizard opens:

**General tab:**
- Everything should already be filled in
- Click **Security** at the top

**Security tab:**
- Everything should already be configured
- Click **Definition** at the top

**Definition tab:**
- You should see 4 actions listed
- Click **Create connector** at the top-right

### Step 6: Create a Connection (2 minutes)

1. After creating the connector, click the **Test** tab.
2. Click **+ New connection**.
3. A window will pop up to sign in.
4. Sign in with your Azure account and approve the permissions.

Done! Your connector is ready to use.

### Step 7: Test It (2 minutes)

Let's make sure it works:

1. Still in the **Test** tab, make sure your new connection is selected.
2. Find the **Get Blob Tags** action.
3. Fill in:
   - **Storage Account Name**: Your storage account name (e.g., `mystorageaccount`).
   - **Container Name**: The name of one of your containers.
   - **Blob Name**: The name of a file in that container.
4. Click **Test operation**.

You should see the file's tags (or an empty list if it has no tags yet).

## How to Use in Power Automate

1. Create a new flow in Power Automate.
2. Add a new action.
3. Search for "Azure Blob Storage Index Tags".
4. Pick the action you want (Get Tags, Set Tags, or Find Files).
5. If you haven't created a connection yet, you'll be prompted to create one.
   - **Connection Name**: Give your connection a name.
   - **Storage Account Name**: Type your storage account name (just the name, not the full URL, e.g., `mystorageaccount`).
   - Click **Create**.
   - Sign in with your Azure account.
6. Fill in the details for the action.
7. Done!

## Common Questions

**Q: I get an "Unauthorized" error. What's wrong?**
- Make sure you assigned all three roles (Reader, Storage Blob Data Owner, Storage Blob Data Reader) to your app
- Check that you're signed in with the right account when creating the connection

**Q: It says my storage account name is invalid**
- Use only the account name, not the full URL
- Example: Use `mystorageaccount`, NOT `mystorageaccount.blob.core.windows.net`

**Q: Where do I find my storage account name?**
- Go to the Azure Portal
- Click on your Storage Account
- The name is at the top of the page

## Limitations

- Each file can have up to 10 tags
- Tag names: 1-128 characters
- Tag values: 0-256 characters
- Tags are case-sensitive

## Need Help?

Check out the [Power Platform Connectors GitHub](https://github.com/microsoft/PowerPlatformConnectors) for support and to report issues.
