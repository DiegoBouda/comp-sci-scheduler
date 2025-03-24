#Comp Sci Scheduler
Project Description:
Allowing Computer Science Students and Teachers to login and add, modify event schedule.
- To do list:
Teamwork Agreements
1. To ensure the code is readable, add comments for each class and method, commit share code frequently.
2. Write test before commiting to ensure commited code is funtional.
3. Write skeleton tests tand test before actually implementing methods.
4. Work should be equally devided.
5. Break down application to smaller parts, and make sure each part funcions correctly.
6. Ensure code modularization, make each part testable independantly.

Group-Specific Features
1. Reminders could be set to notify within a time range. Check-in feature, and count total days of check-in of a month.
2. Events categorization, filter and recommendation.


Design:
User is an abstract base class for client and staff with common properties like Userid, name, role. Users have common methods but can
be implemented differently.
Event is the core of the design, it's a scheduled event that interact with users, reminders and other features.
CheckIn class is added for one checkin record, an Event can have a list of checkins and reminders.