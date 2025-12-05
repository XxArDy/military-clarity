Step 1: Environment & Architecture Setup
"Let's start with Step 1.

Create the solution structure following Clean Architecture (Domain, Application, Infrastructure, API).

Create the docker-compose.yml file for PostgreSQL.

Define the Domain Entities: User, Campaign, Donation, RafflePrize, RaffleParticipant, Notification.

Configure EF Core DbContext and generate the initial Migration script. Show me the folder structure and the C# code for Entities."

Step 2: Core Backend Logic (CQRS)
"Step 2: Backend Logic.

Implement MediatR setup.

Create Commands/Queries for: Creating a Campaign, Getting Campaign details (with progress).

Implement FluentValidation for campaign creation (check required fields).

Create a Unit Test for the 'CreateCampaign' handler. Show me the Handler code and the Test code."

Step 3: Frontend Skeleton & UI
"Step 3: Frontend Setup.

Initialize Angular project with Tailwind CSS v4.

Configure i18n for Ukrainian (default) and English.

Create a layout with a Header (Logo, Login, Bell Icon) and Footer.

Create the 'Campaign List' page with cards (mock data for now) that look good on mobile. Show me the HTML and Tailwind classes."

Step 4: LiqPay Integration & Donation Flow
"Step 4: Payments.

Create a Service in Backend for LiqPay signature generation (Sandbox keys).

Create a 'Donation' Command that generates the LiqPay form parameters.

Create a Controller Endpoint for LiqPay Webhook (callback) to handle successful payment status.

When payment is success: Save donation to DB and update Campaign 'CurrentAmount'. Show me the C# LiqPay service and Webhook logic."

Step 5: Raffle Logic & Randomizer
"Step 5: The Raffle System.

Update Donation logic: If amount >= MinRaffleAmount, add user to RaffleParticipant table.

Create a Background Service or an Endpoint 'CloseCampaign' that triggers the lottery.

Implement the logic: Randomly pick a winner from participants.

Mark the winner in the DB. Show me the logic for selecting the winner."

Step 6: Real-time Features (SignalR)
"Step 6: SignalR.

Setup SignalR Hub (NotificationHub).

Backend: Trigger a notification to the Group (CampaignID) when a donation comes in (update progress bar).

Backend: Trigger a private notification to the UserID when they win a raffle.

Frontend: Connect to Hub and show a 'Toast' or update the Bell icon. Show me the Hub code and Angular Service for SignalR."

Step 7: Final Polish & Performance Tests
"Step 7: Performance & Final Checks.

Generate a simple k6 script (load test) to spam the 'Get Campaigns' endpoint to prove performance.

Ensure all text is translatable via i18n files.

Review code for any 'magic strings' or bad practices. Show me the k6 script."