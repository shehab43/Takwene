Instead of letting AI design the architecture from scratch I started from my own base template (https://github.com/shehab43/Template.Api) 
that I've built and used across a few previous projects. It already has Clean Architecture, CQRS/MediatR, JWT, and the conventions 
I normally work with.I did this on purpose. If you ask AI to generate a full solution from zero,
it ends up making a bunch of architectural calls on its own — folder structure, where validation lives, 
how things are wired — and you end up approving code instead of actually designing it.
That's not great when you're the one who has to explain and defend those decisions later.
Working from a template I already know well meant every piece AI generated (handlers, validators, EF configs, etc.)
had to fit inside patterns I understand. Made it way easier to actually catch when something was off, 
instead of just trusting it looked fine.

1.What did AI generate for you, and what did you write or modify yourself?


