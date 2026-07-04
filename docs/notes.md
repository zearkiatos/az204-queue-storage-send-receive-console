# Send and receive messages from Azure Queue storage

## Step 1: Create resource group

```sh
$ az group create --name myResourceGroup --location eastus
```

## Step 2: Declare variables for queue storage creation

```sh
# Declare variables
resourceGroup=myResourceGroup
location=eastus
storAcctName=storactname$RANDOM

# Print storage account name
$ echo $storAcctName
```

## Step 3: Create storage account

```sh
$ az storage account create --resource-group $resourceGroup \
    --name $storAcctName --location $location --sku Standard_LRS
```

## Step 4: Create user principal name variable form your account

```sh
userPrincipal=$(az rest --method GET --url https://graph.microsoft.com/v1.0/me \
    --headers 'Content-Type=application/json' \
    --query userPrincipalName --output tsv)
```

## Step 5: Create resourceID variable

```sh
resourceID=$(az storage account show --resource-group $resourceGroup \
    --name $storAcctName --query id --output tsv)
```

## Step 6: Assign user as a Storage Queue Data Contributor

```sh
$ az role assignment create --assignee $userPrincipal \
    --role "Storage Queue Data Contributor" \
    --scope $resourceID
```