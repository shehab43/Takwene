Instead of letting AI design the architecture from scratch I started from my own base template 
(https://github.com/shehab43/Template.Api) that I've built and used across a few previous projects. 
It already has Clean Architecture, CQRS/MediatR, JWT, and the conventions I normally work with. 
I did this on purpose. If you ask AI to generate a full solution from zero, it ends up making a bunch 
of architectural calls on its own — folder structure, where validation lives, how things are wired — 
and you end up approving code instead of actually designing it. That's not great when you're the one 
who has to explain and defend those decisions later. Working from a template I already know well meant 
every piece AI generated (handlers, validators, EF configs, etc.) had to fit inside patterns I understand. 
Made it way easier to actually catch when something was off, instead of just trusting it looked fine.

## 1. What did AI generate for you, and what did you write or modify yourself? Be honest.

Once the base structure was in place, I started setting up the entities and their relationships so the 
AI could understand what I wanted it to do. I asked it to generate the EntityTypeConfiguration classes, 
but it ignored some validations, so I went back and corrected them manually. Then I asked it to implement 
the first endpoint, but it broke the Repository Pattern and started working directly with the DbContext 
instead — something that wouldn't have happened if it had actually followed the template conventions I 
gave it. I explained the issue and the correct approach, and after that it followed the pattern correctly 
for the rest of the endpoints.

## 2. What security issues did you find (or introduce) in the AI-generated code? How did you handle them?

The main issue was incomplete validation. For example, it didn't validate the ISRC format on the Track 
entity, it just treated it as a plain string. There were a couple of similar gaps on other fields too, 
where the AI added a basic "required" check but skipped the actual format/business rules. I went through 
the validation layer manually and added the missing rules myself, since I couldn't just trust the 
AI-generated validation to catch everything.

## 3. One thing the AI got wrong that you had to fix. What was it and why was it wrong?

I had already built the error handling pipeline myself as part of my template, but the AI didn't 
understand how to actually use it. Instead of returning errors through the pipeline I set up, it kept 
handling errors inconsistently inside individual endpoints, sometimes even throwing exceptions directly 
instead of going through it. I explained to it how the pipeline was supposed to be used and where it 
should hook in, and after that it started using it correctly across the rest of the endpoints.