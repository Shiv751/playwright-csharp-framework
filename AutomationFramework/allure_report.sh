#!/bin/zsh

# Delete existing allure results if DeleteAllReports is set to true in app.config file
if grep -q "<add key=\"DeleteAllReports\" value=\"true\"/>" ./app.config; then
    echo "Deleting existing allure results..."
    rm -rf ./bin/Debug/net8.0/allure-results
else
    echo "Not deleting existing allure results as DeleteAllReports is not set to true."
fi


dotnet clean && dotnet build
if [ $? -ne 0 ]; then
    echo "Build failed. Allure report will not be served."
    exit 1
fi

# dotnet test --filter "FullyQualifiedName~AutomationFramework.Tests.SampleTest.OpenHomePageTest"
dotnet test -v m --filter "FullyQualifiedName~AutomationFramework.Tests.SampleTest.OpenHomePageTest"
if [ $? -ne 0 ]; then
    echo "Tests failed."
fi
# Always serve the report after tests, even if they fail
echo "Generating Allure report..."
allure generate --single-file ./bin/Debug/net8.0/allure-results -o TestReport --clean
allure serve ./bin/Debug/net8.0/allure-results