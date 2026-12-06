# Tests use the NUnit constraint model only

All test code asserts with the constraint model (`Assert.That(actual, constraint)`, `Assert.Multiple`, `Assume.That`, `Throws.*`). The classic asserts (`Assert.AreEqual`, `Assert.IsTrue`, `Assert.IsNotNull`, …, `ClassicAssert`, `CollectionAssert`, `StringAssert`) are not used, and the build rejects them: the test projects compile without NUnit's `nunit.framework.legacy` assembly (see `Macad.Test.targets`), which holds all of them, including the `Assert.AreEqual`-style extension members NUnit 4.5 added back.

## Considered options

- **Keep the classic asserts via `ClassicAssert` or the NUnit 4.5+ extension members.** Rejected: it keeps two assert styles side by side, and NUnit 5 moves the legacy namespaces again.
- **Alias `Assert = ClassicAssert`** (NUnit's migration guide). Rejected: `ClassicAssert` has no `That`/`Multiple`/`Throws`, which the suite uses throughout.
- **Enforce with NUnit.Analyzers severities** (NUnit2001–NUnit2054 as errors). Rejected: NUnit.Analyzers 4.15 doesn't report the classic `Assert.*` extension members, so classic asserts would still compile.

## Consequences

- One assert style everywhere, with constraint-model failure messages.
- Moving to a newer NUnit major version doesn't involve the legacy assert API.
- A classic assert is a compile error (`'Assert' does not contain a definition for 'AreEqual'`), not an analyzer hint, so there's no automatic code fix; write the `Assert.That` form instead.
- Decided while moving from NUnit 3 to NUnit 4 (issue #18), where all ~4,650 classic asserts were converted with the NUnit.Analyzers code fixes.
