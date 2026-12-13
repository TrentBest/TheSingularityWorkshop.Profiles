# Profiles Privacy Model

## Ownership

The default design stance is:

> **Your data is yours.**

The Workshop provides infrastructure for describing, controlling, presenting, and—when explicitly authorized—licensing that data.

Profiles does not transfer ownership merely because a claim exists in a runtime object or persistence adapter.

## Minimum disclosure

An experience should ask for the smallest information necessary.

~~~text
Bad:
    Give the experience the entire user record.

Preferred:
    Resolve the exact proposition the experience needs.
~~~

A trusted host-side verifier can be designed to answer a proposition such as Age >= 21 without disclosing a date of birth. The current default resolver does not provide that privacy guarantee: its predicate receives the original Profile and can read raw claims. Profiles returns only an outcome/proof string from the resolver; it does not implement zero-knowledge proofs or independently verified age checks.

## Exclusion

An exclusion is an explicit owner decision.

The excluded observer receives a minimal **pseudonymous** representation:

~~~text
stable ProfileId
anonymous avatar
no display name
no claims
~~~

The stable `ProfileId` is intentionally retained by the current contract. This is not anonymity or unlinkability: a recipient can correlate separate representations that carry the same ID, even though the display name and claims are withheld. Consumers that require unlinkability must avoid exposing this stable identifier or introduce a host-controlled, recipient-specific pseudonym mapping; Profiles does not currently provide that mapping.

This defines the representation returned by `Profile.RepresentTo`; it is not complete access control. The original in-memory `Profile` still contains its claims. The host application must protect access to that object and enforce authorization at endpoints, persistence, transport, and integrations.

## Observer-specific appearance

Appearance is not identity.

A user can choose different representations for different observers or groups.

~~~text
Public       -> simple avatar
Friends      -> Cheshire Cat
Game guild   -> fantasy creature
Excluded     -> minimal pseudonymous representation
~~~

The renderer is responsible for rendering the representation. Profiles is responsible for the information boundary.

## Access transparency

A profile owner should be able to inspect who has accessed their data.

The core access record contains:

~~~text
ProfileId
ObserverId
Timestamp
~~~

It does not automatically expose the observer's private reason, unrelated profile information, private activity history, or other users' data.

> Transparency about access is not a blanket authorization to inspect the accessor.

## Public availability

Public exposure should be reportable from policy itself.

~~~text
What of my profile is currently public?
~~~

This should not require copying every profile value into a second public database.

## Retention

The domain does not choose retention periods.

Retention depends on purpose, jurisdiction, consent, security requirements, contractual obligations, and operational needs.

A persistence adapter should make retention explicit.

## Verification

A profile claim may eventually be self-declared, imported, verified, expired, disputed, or revoked.

The initial package only carries an optional verification timestamp and provenance.

A future verification layer should define trusted authorities and proof semantics.

## Jurisdiction

Profiles is privacy-oriented infrastructure, not a legal compliance certificate.

Policy layers should enforce jurisdiction-specific requirements without contaminating the neutral domain API.

## Economic use

If a user explicitly chooses to license data, that should be an explicit transaction.

The platform should not silently reinterpret ordinary disclosure as permission to sell.

A future marketplace can represent purpose, buyer, requested claims, permitted representation, price, duration, consent, revocation, settlement, and platform allocation.


## Canonical identity versus public persona

A user may deliberately maintain multiple representations of themselves:

- a canonical profile used for trusted account ownership
- a personal social profile
- a publisher/creator profile
- a commercial identity
- an experience-specific identity

These profiles can be privately linked by trusted infrastructure while remaining separate to ordinary observers.

The privacy goal is not merely to hide a field. It is to avoid revealing the relationship itself.

Only an authorized identity-resolution process should be able to connect the profiles. Legal disclosure, where required, belongs to applicable law and validated legal process; it is not a normal profile permission.

## Data licensing is a user choice

Profiles distinguishes three different actions:

1. **Disclosure** — showing information to an authorized observer.
2. **Verification** — a trusted process may establish a proposition without revealing the underlying fact; the Profiles core itself does not perform that verification.
3. **Licensing** — explicitly offering selected information for an economic purpose.

One does not imply another.

A user who never enables licensing has not implicitly offered their data for sale merely because an attribute is public.

When licensing is enabled, the owner controls the micro-data allow-list. A future marketplace can negotiate the actual transaction and settlement independently.

The platform's economic share is therefore a sustainability mechanism, not a transfer of ownership. The core deliberately does not prescribe a percentage.


## Representation is not enforcement

The Profiles privacy model describes how profile information should be represented to an observer. It does not, on its own, guarantee that every application path obeys that policy.

The host application or a dedicated security component remains responsible for enforcing permissions, protecting the original profile and stored data, securing transport, and validating identity or authority. Access records also require application-provided recording and storage; they are not automatically collected by the core.

SingularityWarehouse's set-based, mathematically bounded security theory can inform integrations and policy design. Profiles should not force that implementation on every consumer, nor imply that a formal model alone guarantees correct enforcement in a running system.


## Useful derivatives and purpose-bound sharing

Privacy and participation are complementary. The intended balance is:

> **Private by default. Useful by permission. Revocable by design.**

A person may choose to use selected data to obtain a useful derivative without exposing the underlying source records to the recipient. For example:

- An owner may authorize selected attributes to find a similar digital avatar. A match is a proposal with provenance and uncertainty, not a declaration of identity.
- An owner may connect a retailer or receipt source for the limited purpose of discovering digital equivalents of physical purchases for an avatar wardrobe. Imported items remain proposals until the owner accepts them.

These examples describe product direction, not current package capabilities. Profiles does not currently connect to stores, ingest receipts, match avatars, or populate wardrobes.

Any future integration should distinguish these permissions:

1. Accessing a source (such as a retailer account or receipt history).
2. Computing a derivative for a named purpose.
3. Retaining that derivative.
4. Disclosing the derivative to a named recipient or Experience.
5. Disclosing the underlying source data.
6. Reusing or redistributing either form for another purpose.

Permission for one step must not imply permission for the others. In particular, permission to calculate an avatar match or wardrobe suggestion does not grant the recipient access to raw receipts, purchase history, or the canonical profile.

The owner should be able to inspect the source, purpose, recipient, relevant inputs, transformation, provenance, and uncertainty behind a result. Imported or matched values should be reviewable and correctable before adoption into a canonical profile or avatar. Discovering an item is not permission to purchase it, accept a license, transfer ownership, or spend currency.

Revocation must stop future access and use where the host and source integration support it. The system must be honest about already-disclosed copies or records that cannot technically be recalled. Retention, deletion, and downstream obligations belong to the host, connector, and applicable agreements; the domain must not imply that a local revocation magically erases external copies.

Observer and purpose contexts remain distinct: owner, friend, named person, group, Experience, shop, operator, and data buyer are not one universal audience. A disclosure decision for one context does not become global publication.
