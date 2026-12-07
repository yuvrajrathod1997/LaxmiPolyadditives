(function () {
    "use strict";

    // ---- Sticky header shadow + back-to-top ----
    var header = document.getElementById("siteHeader");
    var toTop = document.getElementById("toTop");
    function onScroll() {
        var y = window.scrollY;
        if (header) header.classList.toggle("is-scrolled", y > 10);
        if (toTop) toTop.classList.toggle("show", y > 500);
    }
    window.addEventListener("scroll", onScroll, { passive: true });
    onScroll();
    if (toTop) toTop.addEventListener("click", function (e) { e.preventDefault(); window.scrollTo({ top: 0 }); });

    // ---- Products dropdown opens on hover (desktop) ----
    var mega = document.querySelector(".nav-item.mega");
    if (mega && window.bootstrap) {
        var toggle = mega.querySelector("[data-bs-toggle='dropdown']");
        var dd = bootstrap.Dropdown.getOrCreateInstance(toggle);
        var hoverable = window.matchMedia("(hover: hover) and (min-width: 992px)");
        var timer;
        mega.addEventListener("mouseenter", function () { if (hoverable.matches) { clearTimeout(timer); dd.show(); } });
        mega.addEventListener("mouseleave", function () { if (hoverable.matches) { timer = setTimeout(function () { dd.hide(); }, 150); } });
    }

    // ---- Reveal on scroll ----
    var revealEls = document.querySelectorAll(".reveal");
    if ("IntersectionObserver" in window) {
        var io = new IntersectionObserver(function (entries) {
            entries.forEach(function (en) {
                if (en.isIntersecting) { en.target.classList.add("in"); io.unobserve(en.target); }
            });
        }, { rootMargin: "0px 0px -8% 0px" });
        revealEls.forEach(function (el, i) {
            el.style.transitionDelay = (i % 4) * 70 + "ms";
            io.observe(el);
        });
    } else {
        revealEls.forEach(function (el) { el.classList.add("in"); });
    }

    // ---- Helpers ----
    function escapeRe(s) { return s.replace(/[.*+?^${}()|[\]\\]/g, "\\$&"); }
    function highlight(root, q) {
        root.querySelectorAll("mark").forEach(function (m) { m.replaceWith(document.createTextNode(m.textContent)); });
        root.normalize();
        if (!q) return;
        var re = new RegExp("(" + escapeRe(q) + ")", "ig");
        var walker = document.createTreeWalker(root, NodeFilter.SHOW_TEXT);
        var nodes = [];
        while (walker.nextNode()) nodes.push(walker.currentNode);
        nodes.forEach(function (n) {
            if (!re.test(n.nodeValue)) return;
            var span = document.createElement("span");
            span.innerHTML = n.nodeValue.replace(/[&<>]/g, function (c) { return { "&": "&amp;", "<": "&lt;", ">": "&gt;" }[c]; }).replace(re, "<mark>$1</mark>");
            n.replaceWith.apply(n, Array.from(span.childNodes));
            re.lastIndex = 0;
        });
    }

    // ---- Product page: filter spec tables (handles merged cells) ----
    var tableFilter = document.getElementById("tableFilter");
    if (tableFilter) {
        var specs = Array.from(document.querySelectorAll(".spec")).map(function (spec) {
            var tbody = spec.querySelector("tbody");
            var original = tbody.cloneNode(true);
            // Expand rowspans into a flat list of full rows.
            var flat = [];
            var carry = [];
            var nCols = spec.querySelectorAll("thead th").length;
            Array.from(original.rows).forEach(function (tr) {
                var src = Array.from(tr.cells);
                var row = document.createElement("tr");
                for (var col = 0; col < nCols; col++) {
                    if (carry[col] && carry[col].left > 0) {
                        row.appendChild(carry[col].cell.cloneNode(true));
                        carry[col].left--;
                        continue;
                    }
                    var td = src.shift();
                    if (!td) break;
                    var span = parseInt(td.getAttribute("rowspan") || "1", 10);
                    var copy = td.cloneNode(true);
                    copy.removeAttribute("rowspan");
                    copy.classList.remove("cell-shared");
                    carry[col] = span > 1 ? { cell: copy, left: span - 1 } : null;
                    row.appendChild(copy.cloneNode(true));
                }
                flat.push(row);
            });
            return { spec: spec, tbody: tbody, original: original, flat: flat, count: spec.querySelector(".spec__count") };
        });
        var counter = document.getElementById("tableFilterCount");

        tableFilter.addEventListener("input", function () {
            var q = tableFilter.value.trim().toLowerCase();
            var total = 0;
            specs.forEach(function (s) {
                s.tbody.innerHTML = "";
                if (!q) {
                    Array.from(s.original.rows).forEach(function (r) { s.tbody.appendChild(r.cloneNode(true)); });
                    s.spec.classList.remove("is-empty");
                    s.count.textContent = s.flat.length + " grades";
                    total += s.flat.length;
                    return;
                }
                var hits = s.flat.filter(function (r) { return r.textContent.toLowerCase().indexOf(q) > -1; });
                hits.forEach(function (r) { s.tbody.appendChild(r.cloneNode(true)); });
                highlight(s.tbody, q);
                s.spec.classList.toggle("is-empty", hits.length === 0);
                s.count.textContent = hits.length + " of " + s.flat.length;
                total += hits.length;
            });
            counter.textContent = q ? total + (total === 1 ? " match" : " matches") : "";
        });
    }

    // ---- Products page: grade finder ----
    var finderInput = document.getElementById("finderInput");
    if (finderInput) {
        var body = document.getElementById("finderBody");
        var rows = Array.from(body.rows);
        var countEl = document.getElementById("finderCount");
        var empty = document.getElementById("finderEmpty");
        var chips = Array.from(document.querySelectorAll(".chip"));
        var family = "";

        function run() {
            var q = finderInput.value.trim().toLowerCase();
            var shown = 0;
            rows.forEach(function (r) {
                var ok = (!family || r.dataset.family === family) && (!q || r.dataset.text.indexOf(q) > -1);
                r.hidden = !ok;
                if (ok) { shown++; highlight(r.querySelector(".cell-app"), q); highlight(r.querySelector(".cell-grade"), q); }
            });
            empty.hidden = shown > 0;
            countEl.textContent = shown === rows.length ? "Showing all " + rows.length + " grades" : "Showing " + shown + " of " + rows.length + " grades";
        }

        finderInput.addEventListener("input", run);
        chips.forEach(function (c) {
            c.addEventListener("click", function () {
                chips.forEach(function (x) { x.classList.remove("active"); });
                c.classList.add("active");
                family = c.dataset.family;
                run();
            });
        });
        document.querySelectorAll(".quick").forEach(function (b) {
            b.addEventListener("click", function () { finderInput.value = b.dataset.q; run(); finderInput.focus(); });
        });
        var initial = new URLSearchParams(location.search).get("q");
        if (initial) finderInput.value = initial;
        run();
    }
})();
