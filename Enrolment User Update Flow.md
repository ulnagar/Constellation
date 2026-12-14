```mermaid
flowchart TD
    subgraph EU [Email Update]
        direction LR
        EU1[[Send update notification email to old address]] --> EU2[[Send update notification email to new address with confirmation link]]
        EU2 --> EU3{Confirmation link visited}
        EU3 -- "Yes" --> EU4[Update user account with confirmed email]
        EU4 --> EU5[Update parent record with confirmed email]
        EU3 -- "No (Timed out)" --> EUC[Reject change]
    end
    subgraph PU [Phone Update]
        direction LR
        PU1[[Send update notification txt to old number]] --> PU2[[Send update notification txt to new number with confirmation token]]
        PU2 --> PU3{User enters confirmation token on profile page}
        PU3 -- "Yes" --> PU4[Update user account with confirmed number]
        PU4 --> PU5[Update parent record with confirmed number]
        PU3 -- "No (Timed out)" --> PUC[Reject change]
    end

    %% Main flow wrapped in its own borderless subgraph, declared LAST so it lands on the left
    subgraph MAIN [" "]
        B([Parent details update requested]) --> E{Email change?}
        E ~~~ S1[" "]
        E -- "No" ---> P{Phone change?}
        P ~~~ S2[" "]
        P -- "No" ---> F([Update remaining properties])
    end

    E -- "Yes" --> EU
    P -- "Yes" --> PU

    style MAIN fill:none,stroke:none
    classDef spacer fill:none,stroke:none,color:transparent
    class S1,S2 spacer
```