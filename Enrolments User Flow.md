```mermaid
flowchart TD
    B([Confirmation link used]) --> P{Parent with the new email?}
    P -- "None, or the user's own" --> U1[Update own parent email]
    P -- "Linked to another user" --> X[[Block change]]
    P -- "No user linked" --> Q{Own parent has students or applications?}
    Q -- No --> D1[Link user to found parent, delete own empty parent]
    Q -- Yes --> R[Re-point links to found parent, then delete own parent]
```