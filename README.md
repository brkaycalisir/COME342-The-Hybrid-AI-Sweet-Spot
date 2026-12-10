# The Hybrid AI Sweet Spot (COME 342)

**Authors:** İlayda Ertaş, Berkay Çalışır  
**Paper:** *The Hybrid AI Sweet Spot: An Experimental Study of Productivity and Structural Stability in AI-Assisted Software Development*

An empirical software engineering study investigating how varying levels of Large Language Model (LLM) participation impact development velocity, debugging burden, logical cohesion, and architectural stability in a tightly coupled 2D Unity platformer (**Red Box Dodger**).

---

## Repository Structure

* **`manual/`**: Baseline 2D platformer built entirely from scratch without AI assistance or external code repositories (0% AI).
* **`hybrid/`**: Human-in-the-loop workflow combining AI-assisted implementation with human architectural supervision and validation (50% AI).
* **`ai-assisted/`**: Autonomous AI-driven workflow where code generation, debugging, and structural problem-solving were delegated to LLM assistants (100% AI).
* **`report/`**: Full academic research paper (`PDF`) detailing methodology, error typology, and structural evaluation.

---

## Experimental Setup & Standardized Tasks

All three versions of **Red Box Dodger** were implemented in **Unity (2D URP)** using C# across an identical 8-step roadmap to isolate methodology impact:

1. Character horizontal movement
2. Jump mechanic implementation
3. Enemy patrol behavior
4. Enemy collision handling
5. Hazard object integration (lava ground)
6. Camera follow system
7. Win/Loss state transition interface
8. Restart button functionality

---

## Key Experimental Results

| Metric | Manual (0% AI) | Hybrid (50% AI) | Fully AI-Assisted (100% AI) |
| :--- | :---: | :---: | :---: |
| **Total Completion Time** | **63 min** | **46 min** (-26.9%) | **35 min** (-44.4%) |
| **Logical Consistency** | High | High | Low |
| **Physics Calibration** | Correct | Correct | Critical Error |
| **Code Modularity** | High | Moderate–High | Low |
| **Debugging Scope** | Local (15s–5m) | Local–Moderate (~20s) | System-wide (Recursive) |
| **Architectural Stability** | High | High | Low |
| **Final Functional State** | **Functional** | **Functional** | **Unstable** |

---

## Core Contributions

* **The Hybrid AI Sweet Spot:** Demonstrates an inverted-U operational equilibrium where moderate human–AI collaboration yields substantial productivity gains (**26.9% faster** than manual) while preserving high architectural stability and local debugging control.
* **Structural Knotting:** Defines a recursive software dependency conflict state observed in full-AI workflows, where iterative AI-generated fixes modify unrelated modules, disrupt previously stable subsystems, and expand architectural entanglement rather than restoring system coherence.
* **Error Typology Shift:** Reveals that higher AI autonomy shifts defect patterns from isolated, locally repairable syntax/UI bugs (Manual) to logic-level contradictions (Hybrid: e.g., dual jump triggers on key press and release) and system-level breakdowns (Full AI: Unity New Input System mismatches and gravity/physics misalignments).

---

## How to Run

1. Clone this repository:
   ```bash
   git clone [https://github.com/brkaycalisir/The-Hybrid-AI-Sweet-Spot-COME-342.git](https://github.com/brkaycalisir/The-Hybrid-AI-Sweet-Spot-COME-342.git)
