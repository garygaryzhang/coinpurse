-- Accounts are the places money lives: a checking account, a credit card, a cash envelope.
CREATE TABLE accounts (
    id              BIGINT GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    name            TEXT           NOT NULL CHECK (length(trim(name)) BETWEEN 1 AND 100),
    type            TEXT           NOT NULL CHECK (type IN ('checking', 'savings', 'credit_card', 'cash')),
    currency        CHAR(3)        NOT NULL DEFAULT 'USD',
    opening_balance NUMERIC(14, 2) NOT NULL DEFAULT 0,
    created_at      TIMESTAMPTZ    NOT NULL DEFAULT now()
);

CREATE UNIQUE INDEX ux_accounts_name ON accounts (lower(name));
