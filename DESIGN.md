# FrediTech Solutions — DESIGN.md

Design system for FrediTech Solutions, a web design & digital services company based in Portugal.

---

## Brand Identity

- **Name**: FrediTech Solutions
- **Tagline**: Web Design & Digital Services Portugal
- **Tone**: Professional, modern, trustworthy, direct
- **Audience**: Portuguese small and medium businesses
- **Value props**: Starting at €80 · Fast delivery · Transparent pricing · 48h response guarantee

---

## Color Palette

### Core Tokens

```
--bg:      #0a0a0f   /* Page background — near black */
--surface: #111118   /* Cards, modals, panels */
--text:    #f0f0f5   /* Primary text — off-white */
--muted:   #6b6b80   /* Secondary/helper text */
--accent:  #00e5ff   /* Cyan — primary action color */
--border:  rgba(255,255,255,0.07)  /* Subtle dividers */
--glow:    0 0 40px rgba(0,229,255,0.15)  /* Accent glow effect */
```

### Extended Palette

| Role          | Value                      | Usage                          |
|---------------|----------------------------|--------------------------------|
| Accent        | `#00e5ff`                  | CTAs, links, highlights        |
| Accent dim    | `rgba(0,229,255,0.1)`      | Hover states, subtle fills     |
| Accent glow   | `rgba(0,229,255,0.15)`     | Box shadows, glowing borders   |
| Purple        | `#7c3aed`                  | Secondary accent, tags         |
| Purple dim    | `rgba(124,58,237,0.15)`    | Purple badge backgrounds       |
| Background    | `#0a0a0f`                  | Root page background           |
| Surface       | `#111118`                  | Card/panel backgrounds         |
| Overlay       | `rgba(10,10,15,0.8)`       | Modal backdrops                |
| Border subtle | `rgba(255,255,255,0.07)`   | Card borders, dividers         |
| Border accent | `rgba(0,229,255,0.2)`      | Active/focused borders         |
| Text primary  | `#f0f0f5`                  | Main content text              |
| Text muted    | `#6b6b80`                  | Captions, metadata, labels     |
| White         | `#FFFFFF`                  | High-contrast elements         |

---

## Typography

### Font Families

- **Display/Headings**: `'Syne', sans-serif` — bold, geometric, modern
- **Body/UI**: `'DM Sans', sans-serif` — clean, readable, friendly
- **Code**: `monospace`

### Type Scale

| Token        | Size                       | Weight | Letter Spacing | Usage              |
|--------------|----------------------------|--------|----------------|--------------------|
| Display XL   | `clamp(3rem, 7vw, 5.5rem)` | 800    | -0.03em        | Hero headline      |
| Display L    | `clamp(2rem, 4vw, 3rem)`   | 700    | -0.03em        | Section titles     |
| Heading 1    | `3.5rem`                   | 800    | -0.03em        | Primary headings   |
| Heading 2    | `2.8rem`                   | 700    | -0.02em        | Section headers    |
| Heading 3    | `2.2rem`                   | 700    | -0.02em        | Card titles        |
| Heading 4    | `2rem`                     | 700    | -0.02em        | Sub-section titles |
| Body L       | `1.2–1.3rem`               | 400    | 0              | Lead text          |
| Body         | `1rem`                     | 400    | 0              | Default body       |
| Body S       | `0.9–0.95rem`              | 400    | 0              | Secondary content  |
| Caption      | `0.75–0.85rem`             | 400    | 0              | Labels, metadata   |
| Tiny         | `0.7rem`                   | 400    | 0              | Fine print, badges |

---

## Spacing & Layout

### Base Unit: `8px`

| Token  | Value   | Usage                       |
|--------|---------|-----------------------------|
| `xs`   | `4px`   | Tight gaps, inline spacing  |
| `sm`   | `8px`   | Component internal padding  |
| `md`   | `16px`  | Standard padding            |
| `lg`   | `24px`  | Section padding             |
| `xl`   | `40px`  | Large section gaps          |
| `2xl`  | `64px`  | Section vertical rhythm     |
| `3xl`  | `96px`  | Hero spacing                |

### Container

- Max width: `1200px`
- Side padding: `24px` (mobile), `40px` (desktop)
- Section padding: `80px 0` (vertical)

### Grid

- 12-column grid on desktop
- Single column on mobile
- Gap: `24px`

### Border Radius

| Component  | Radius  |
|------------|---------|
| Buttons    | `6px`   |
| Cards      | `12px`  |
| Modals     | `16px`  |
| Badges     | `4px`   |
| Avatars    | `50%`   |

---

## Components

### Navbar

- Fixed top, full width
- Background: `rgba(10,10,15,0.8)` with `backdrop-filter: blur(16px)`
- Border bottom: `rgba(255,255,255,0.07)`
- Height: `64px`
- Logo: `'Syne'` bold, `#00e5ff` accent color
- Nav links: `#6b6b80`, hover `#f0f0f5`, `font-weight: 500`
- CTA button: Primary button (see Buttons)

### Buttons

**Primary**
```css
background: #00e5ff;
color: #0a0a0f;
font-weight: 700;
padding: 12px 24px;
border-radius: 6px;
border: none;
transition: all 0.2s;
```
Hover: `background: rgba(0,229,255,0.85)`, slight `translateY(-1px)`, add glow shadow.

**Secondary / Outline**
```css
background: transparent;
color: #00e5ff;
border: 1px solid rgba(0,229,255,0.4);
padding: 12px 24px;
border-radius: 6px;
font-weight: 600;
```
Hover: `background: rgba(0,229,255,0.08)`, `border-color: #00e5ff`.

**Ghost**
```css
background: rgba(255,255,255,0.05);
color: #f0f0f5;
border: 1px solid rgba(255,255,255,0.07);
padding: 10px 20px;
border-radius: 6px;
```

### Cards

```css
background: #111118;
border: 1px solid rgba(255,255,255,0.07);
border-radius: 12px;
padding: 28px 32px;
transition: border-color 0.2s, box-shadow 0.2s;
```
Hover: `border-color: rgba(0,229,255,0.2)`, `box-shadow: 0 0 40px rgba(0,229,255,0.08)`.

### Service Cards

Cards with icon, title, description, and optional price badge.
- Icon: 40×40px, `#00e5ff`, inside a `rgba(0,229,255,0.08)` circle
- Title: `1.2rem`, `font-weight: 700`, `#f0f0f5`
- Description: `0.9rem`, `#6b6b80`, line-height `1.6`
- Price badge: `rgba(0,229,255,0.1)` background, `#00e5ff` text, `border-radius: 4px`

### Pricing Cards

- Highlight "featured" plan with `border-color: rgba(0,229,255,0.4)` and top glow
- Price display: large `Syne` heading + small period label
- Feature list: checkmark icon in `#00e5ff`, items in `#f0f0f5`
- CTA: Full-width primary button at bottom

### Badges / Tags

```css
padding: 4px 10px;
border-radius: 4px;
font-size: 0.75rem;
font-weight: 600;
```
Variants: Accent (`rgba(0,229,255,0.1)` bg, `#00e5ff` text), Purple (`rgba(124,58,237,0.15)` bg, `#7c3aed` text).

### Input Fields

```css
background: #111118;
border: 1px solid rgba(255,255,255,0.07);
border-radius: 6px;
color: #f0f0f5;
padding: 12px 16px;
font-family: 'DM Sans', sans-serif;
font-size: 1rem;
```
Focus: `border-color: rgba(0,229,255,0.4)`, `box-shadow: 0 0 0 2px rgba(0,229,255,0.1)`.
Placeholder: `color: #6b6b80`.

### Section Dividers

Horizontal rule: `border: none; border-top: 1px solid rgba(255,255,255,0.07); margin: 64px 0;`

### Hero Section

- Full-width, centered layout
- Pre-headline badge: small cyan badge above main title
- Main title: Display XL, `'Syne'`, `#f0f0f5`, tight letter-spacing
- Subtitle: `1.2rem`, `#6b6b80`, max-width `560px`, centered
- CTA group: Primary + Secondary buttons side by side, `gap: 16px`
- Background: optional subtle radial gradient `radial-gradient(ellipse at 50% 0%, rgba(0,229,255,0.05) 0%, transparent 60%)`

### Stats / Social Proof Bar

Horizontal bar with 3–4 metrics (e.g., "50+ Projects · Starting at €80 · 48h Response").
- Background: `rgba(0,229,255,0.03)` with `border: 1px solid rgba(0,229,255,0.08)`
- Font: `0.85rem`, `#6b6b80`, numbers in `#f0f0f5`, `font-weight: 700`

### Footer

- Background: `#0a0a0f`
- Top border: `rgba(255,255,255,0.07)`
- Logo + tagline on the left
- Links in `#6b6b80`, hover `#f0f0f5`
- Copyright: `0.8rem`, `#6b6b80`
- Social icons: 32×32px ghost buttons

---

## Iconography

- Style: Phosphor Icons or similar line-icon set
- Weight: Regular (1.5px stroke)
- Size: 20px (inline), 24px (standalone), 40px (feature icons)
- Color: Inherit from context; accent icons use `#00e5ff`

---

## Motion & Animation

- **Duration**: `200ms` (micro), `350ms` (transitions), `600ms` (entrances)
- **Easing**: `ease-out` for entrances, `ease-in-out` for state changes
- Hover lifts: `transform: translateY(-2px)`
- Fade-in on scroll: `opacity: 0 → 1`, `translateY(16px) → 0`
- No distracting animations; prefer subtle and purposeful

---

## Elevation / Shadow

| Level | Value                                     | Usage            |
|-------|-------------------------------------------|------------------|
| 0     | none                                      | Flat elements    |
| 1     | `0 1px 3px rgba(0,0,0,0.4)`              | Cards at rest    |
| 2     | `0 4px 12px rgba(0,0,0,0.5)`             | Elevated cards   |
| 3     | `0 0 40px rgba(0,229,255,0.15)`           | Glowing elements |
| 4     | `0 0 0 2px rgba(0,229,255,0.1)`           | Focus rings      |

---

## Responsive Breakpoints

| Name     | Width     |
|----------|-----------|
| Mobile   | `< 768px` |
| Tablet   | `≥ 768px` |
| Desktop  | `≥ 1024px`|
| Wide     | `≥ 1280px`|

---

## Writing Style (UI Copy)

- Language: Portuguese (Portugal / pt-PT)
- Tone: Direct, professional, helpful — not corporate jargon
- CTAs: Action-first ("Pedir Orçamento", "Ver Serviços", "Contactar")
- Numbers: Use `€` prefix and `.` as thousands separator (e.g., `€1.200`)
- Always communicate speed, affordability, and trustworthiness
