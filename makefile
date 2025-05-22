# Define project directories
API_PROJECT=HealthSync.Api
DATA_PROJECT=HealthSync.EF
MIGRATION_NAME?=NewMigration
CONTEXT?=ApplicataionDbContext

# Default target
all: run

# Run the application
run:
	@echo "Running the application..."
	dotnet run --project $(API_PROJECT)

# Build the solution
build:
	@echo "Building the solution..."
	dotnet build

# Add a migration to the Data project
migrate-add:
	@echo "Adding migration $(MIGRATION_NAME)..."
	dotnet ef migrations add $(MIGRATION_NAME) --project $(DATA_PROJECT) --startup-project $(API_PROJECT) --context $(CONTEXT)

# Update the database with migrations
migrate-update:
	@echo "Updating the database..."
	dotnet ef database update --project $(DATA_PROJECT) --startup-project $(API_PROJECT) --context $(CONTEXT)

# Run unit tests
test:
	@echo "Running tests..."
	dotnet test

# Clean the project
clean:
	@echo "Cleaning the solution..."
	dotnet clean

# Restore NuGet packages
restore:
	@echo "Restoring packages..."
	dotnet restore HealthSync.sln

# Publish the project for release
publish:
	@echo "Publishing the project..."
	dotnet publish --configuration Release

# Clean, build, and run all tests (CI-like)
ci: clean restore build test
	@echo "CI pipeline finished successfully."

# Help target to explain the commands
help:
	@echo "Available commands:"
	@echo "  run                - Run the application"
	@echo "  build              - Build the solution"
	@echo "  migrate-add        - Add a migration (use MIGRATION_NAME=<Name> to set the migration name)"
	@echo "  migrate-update     - Update the database"
	@echo "  test               - Run unit tests"
	@echo "  clean              - Clean the solution"
	@echo "  restore            - Restore NuGet packages"
	@echo "  publish            - Publish the project"
	@echo "  ci                 - Run clean, restore, build, and test (for CI/CD)"
	@echo "  help               - Show this help message"
