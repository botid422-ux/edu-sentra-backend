(function () {
    if (window.__swaggerAuthEnhancerLoaded) return;
    window.__swaggerAuthEnhancerLoaded = true;

    const CONFIG = {
        apiVersions: ['v1'],
        defaultVersion: 'v1',
        loginEndpointTemplate: '/api/{version}/auth/login',
        selectRoleEndpointTemplate: '/api/{version}/auth/select-role',
        refreshEndpointTemplate: '/api/{version}/auth/refresh',
        logoutEndpointTemplate: '/api/{version}/auth/logout',
        localStorageKey: 'swagger_auth_session',
        versionStorageKey: 'swagger_api_version',
        bearerSchemeKey: 'Bearer',
        tokenExpiryBufferSeconds: 60,
        autoRefreshEnabled: true,
        tagFilterStorageKey: 'swagger_tag_filter_state',
        themeStorageKey: 'swagger_theme_mode',
        defaultTheme: 'light'
    };

    const TAG_ORDER = [
        'Auth',
        'Foundation',
        'Files',
        'Location',

        'School Registration',
        'Registration',
        'Public School',
        'PublicSchool',
        'Super Admin',
        'SuperAdmin',
        'School',
        'Profile',
        'School Admin Requests',
        'SchoolAdminRequests',
        'School Code Requests',
        'SchoolCodeRequests',
        'School Payment Methods',
        'SchoolPaymentMethods',
        'Guardian Relationship Types',
        'GuardianRelationshipTypes',

        'Academic Setup',
        'Academic Year',
        'AcademicYears',
        'Class + Section',
        'Classes',
        'Sections',
        'Subject',
        'Subjects',
        'Holiday',
        'Holidays',
        'Grade Scale',
        'GradeScales',

        'Teacher',
        'Teacher Applications',
        'TeacherApplications',
        'Teachers',
        'Teacher Roles',
        'TeacherRoles',
        'Teacher Assignments',
        'TeacherAssignments',

        'Student',
        'Student Registration',
        'StudentApplications',
        'Student Applications',
        'Students',
        'StudentController',
        'Guardians',
        'Guardian',
        'Guardian Applications',
        'GuardianApplications',
        'Guardian Links',
        'GuardianLinks',

        'Enrollment',
        'Enrollments',
        'Promotion',
        'Promotions',

        'Timetable',
        'BellSchedules',
        'Timetables',

        'Attendance',
        'AttendanceReports',
        'Attendance Reports',
        'LeaveRequests',
        'Leave Requests',

        'Exams & Results',
        'Exams',
        'Exam',
        'ExamSections',
        'Exam Section',
        'ExamPapers',
        'Exam Paper',
        'Marks',
        'Mark',
        'Results',
        'Result',

        'Fees & Payments',
        'FeeHeads',
        'Fee Head',
        'ClassFeeStructures',
        'Class Fee Structure',
        'StudentFees',
        'Student Fee',
        'PaymentProofs',
        'Payment Proof',
        'Receipts',
        'Receipt',

        'Content & Events',
        'Notices',
        'Notice',
        'StudyMaterials',
        'Study Material',
        'Assignments',
        'Assignment',
        'AssignmentSubmissions',
        'Assignment Submission',
        'Events',
        'Event',
        'EventMedia',
        'Event Media',

        'Library',
        'Books',
        'Book',
        'BookIssues',
        'Book Issue',

        'System',
        'Notifications',
        'Notification',
        'DeviceTokens',
        'Device Token',
        'AuditLogs',
        'Audit Log',
        'AuditLogRequests',
        'Audit Log Request',
        'Dashboard',
        'SchoolAdmin',
        'Reports',
        'Report'
    ];

    const PATHS = {
        requiresRoleSelection: ['RequiresRoleSelection', 'requiresRoleSelection'],
        temporaryToken: ['TemporaryToken', 'temporaryToken'],
        roles: ['Roles', 'roles'],
        token: [
            'AccessToken', 'accessToken',
            'Tokens.AccessToken', 'Tokens.accessToken',
            'tokens.accessToken', 'tokens.AccessToken',
            'Data.AccessToken', 'Data.accessToken',
            'data.accessToken'
        ],
        refreshToken: [
            'RefreshToken', 'refreshToken',
            'Tokens.RefreshToken', 'Tokens.refreshToken',
            'tokens.refreshToken', 'tokens.RefreshToken',
            'Data.RefreshToken', 'Data.refreshToken',
            'data.refreshToken'
        ],
        accessExpiry: [
            'AccessTokenExpiresAt', 'accessTokenExpiresAt',
            'Tokens.AccessTokenExpiresAt', 'Tokens.accessTokenExpiresAt',
            'tokens.accessTokenExpiresAt',
            'Data.AccessTokenExpiresAt', 'Data.accessTokenExpiresAt',
            'data.accessTokenExpiresAt'
        ],
        roleType: ['RoleType', 'roleType', 'Tokens.RoleType', 'tokens.roleType'],
        schoolName: ['SchoolName', 'schoolName', 'Tokens.SchoolName', 'tokens.schoolName']
    };

    let autoRefreshTimer = null;
    let tagFilterModal = null;
    let tagFilterButton = null;
    let themeToggleButton = null;
    let tagFilterHost = null;
    let lastRenderedTagsKey = '';

    function endpoint(template) {
        const version = loadVersion();
        return `${window.location.origin}${template.replace('{version}', version)}`;
    }

    function saveVersion(version) {
        try { localStorage.setItem(CONFIG.versionStorageKey, version); } catch { }
    }

    function loadVersion() {
        try { return localStorage.getItem(CONFIG.versionStorageKey) || CONFIG.defaultVersion; } catch { return CONFIG.defaultVersion; }
    }

    function saveSession(data) {
        try { localStorage.setItem(CONFIG.localStorageKey, JSON.stringify(data)); } catch { }
    }

    function loadSession() {
        try {
            const raw = localStorage.getItem(CONFIG.localStorageKey);
            return raw ? JSON.parse(raw) : null;
        } catch {
            return null;
        }
    }

    function clearSession() {
        try { localStorage.removeItem(CONFIG.localStorageKey); } catch { }
        stopAutoRefresh();
    }

    function getApiData(json) {
        return json?.Data ?? json?.data ?? json;
    }

    function getByPath(obj, path) {
        if (!obj || !path) return undefined;
        return path.split('.').reduce((acc, key) => (acc == null ? undefined : acc[key]), obj);
    }

    function pickFirst(obj, paths) {
        for (const path of paths) {
            const value = getByPath(obj, path);
            if (value !== undefined && value !== null && value !== '') return value;
        }
        return null;
    }

    function hasAccessToken(obj) {
        return !!pickFirst(obj, PATHS.token);
    }

    function resolvePayloadCandidates(json) {
        const data = getApiData(json);
        return [
            data,
            data?.Tokens,
            data?.tokens,
            json,
            json?.Data,
            json?.data,
            json?.Data?.Tokens,
            json?.Data?.tokens,
            json?.data?.Tokens,
            json?.data?.tokens
        ].filter(Boolean);
    }

    function resolveTokenPayload(json) {
        const candidates = resolvePayloadCandidates(json);
        for (const candidate of candidates) {
            if (hasAccessToken(candidate)) return candidate;
        }
        return null;
    }

    function resolveRoleSelectionPayload(json) {
        const candidates = resolvePayloadCandidates(json);
        for (const candidate of candidates) {
            const requires = pickFirst(candidate, PATHS.requiresRoleSelection);
            const temporaryToken = pickFirst(candidate, PATHS.temporaryToken);
            const roles = pickFirst(candidate, PATHS.roles);
            if (requires && temporaryToken && Array.isArray(roles) && roles.length > 0) {
                return candidate;
            }
        }
        return null;
    }

    function parseError(json, res) {
        const fallback = `${res.status} ${res.statusText}`;
        const msg = json?.Message || json?.message || json?.title || json?.detail;
        if (msg) return msg;
        if (Array.isArray(json?.Errors) && json.Errors.length > 0) return json.Errors.join('; ');
        if (Array.isArray(json?.errors) && json.errors.length > 0) return json.errors.join('; ');
        return fallback;
    }

    function parseJwtExpiry(token) {
        try {
            const payload = JSON.parse(atob(token.split('.')[1].replace(/-/g, '+').replace(/_/g, '/')));
            return payload?.exp ? payload.exp * 1000 : null;
        } catch {
            return null;
        }
    }

    function getAccessExpiryMs(tokenPayload) {
        const fromApi = pickFirst(tokenPayload, PATHS.accessExpiry);
        if (fromApi) {
            const parsed = Date.parse(fromApi);
            if (!Number.isNaN(parsed)) return parsed;
        }
        const token = pickFirst(tokenPayload, PATHS.token);
        return token ? parseJwtExpiry(token) : null;
    }

    function isNearExpiry(expiresAt) {
        if (!expiresAt) return false;
        return Date.now() >= (expiresAt - CONFIG.tokenExpiryBufferSeconds * 1000);
    }

    function authorizeWithToken(token) {
        if (!token) return;
        const clean = token.toLowerCase().startsWith('bearer ') ? token.substring(7).trim() : token.trim();
        try {
            window.ui?.authActions?.authorize({
                [CONFIG.bearerSchemeKey]: {
                    name: CONFIG.bearerSchemeKey,
                    schema: { type: 'http', scheme: 'bearer', bearerFormat: 'JWT' },
                    value: clean
                }
            });
        } catch { }
    }

    function deAuthorize() {
        try { window.ui?.authActions?.logout([CONFIG.bearerSchemeKey]); } catch { }
    }

    function stopAutoRefresh() {
        if (!autoRefreshTimer) return;
        clearTimeout(autoRefreshTimer);
        autoRefreshTimer = null;
    }

    function scheduleAutoRefresh(expiresAt, refreshCallback) {
        stopAutoRefresh();
        if (!CONFIG.autoRefreshEnabled || !expiresAt) return;
        const runIn = (expiresAt - Date.now()) - (CONFIG.tokenExpiryBufferSeconds * 1000);
        autoRefreshTimer = setTimeout(() => refreshCallback(), Math.max(runIn, 0));
    }

    async function postJson(url, body, accessToken) {
        const headers = { 'Content-Type': 'application/json' };
        if (accessToken) headers.Authorization = `Bearer ${accessToken}`;

        const res = await fetch(url, {
            method: 'POST',
            headers,
            body: JSON.stringify(body)
        });

        let json = null;
        try { json = await res.json(); } catch { }
        return { res, json };
    }

    function addStyles() {
        if (document.getElementById('swagger-auth-style')) return;
        const style = document.createElement('style');
        style.id = 'swagger-auth-style';
        style.textContent = `
        /* Increase modal height */
.swagger-tag-filter-dialog {
    max-height: min(90vh, 800px) !important;
}

/* Enable scrolling for the grid */
.swagger-tag-filter-grid-wrap {
    overflow-y: auto !important;
    max-height: calc(min(90vh, 800px) - 200px) !important;
    padding-right: 8px !important;
}

/* Scrollbar styling for light theme */
body.swagger-theme-light .swagger-tag-filter-grid-wrap::-webkit-scrollbar {
    width: 8px;
}
body.swagger-theme-light .swagger-tag-filter-grid-wrap::-webkit-scrollbar-thumb {
    background: #cbd5e1;
    border-radius: 4px;
}
body.swagger-theme-light .swagger-tag-filter-grid-wrap::-webkit-scrollbar-track {
    background: #f8fafc;
}

/* Scrollbar styling for dark theme */
body.swagger-theme-dark .swagger-tag-filter-grid-wrap::-webkit-scrollbar {
    width: 8px;
}
body.swagger-theme-dark .swagger-tag-filter-grid-wrap::-webkit-scrollbar-thumb {
    background: #475569;
    border-radius: 4px;
}
body.swagger-theme-dark .swagger-tag-filter-grid-wrap::-webkit-scrollbar-track {
    background: #0f172a;
}
            body.swagger-theme-dark.swagger-ui, body.swagger-theme-dark .swagger-ui { background:#0b1120; color:#e5e7eb;  }
            body.swagger-theme-dark .swagger-ui .topbar { background:linear-gradient(90deg,#1f2937,#334155); border-bottom:1px solid #475569; }
            body.swagger-theme-dark .swagger-ui .topbar a, body.swagger-theme-dark .swagger-ui .topbar .download-url-wrapper label, body.swagger-theme-dark .swagger-ui .topbar .download-url-wrapper span { color:#e2e8f0 !important; }
            body.swagger-theme-dark .swagger-ui .info, body.swagger-theme-dark .swagger-ui .scheme-container, body.swagger-theme-dark .swagger-ui .wrapper, body.swagger-theme-dark .swagger-ui .information-container { background:transparent; }
            body.swagger-theme-dark .swagger-ui .scheme-container { box-shadow:none; border-bottom:1px solid #334155; padding:14px 0; background:#111827; }
            body.swagger-theme-dark .swagger-ui .info .title, body.swagger-theme-dark .swagger-ui .info hgroup.main h2, body.swagger-theme-dark .swagger-ui .info hgroup.main h1, body.swagger-theme-dark .swagger-ui .opblock-tag, body.swagger-theme-dark .swagger-ui section.models h4, body.swagger-theme-dark .swagger-ui section.models h5, body.swagger-theme-dark .swagger-ui .model-title, body.swagger-theme-dark .swagger-ui .response-col_status, body.swagger-theme-dark .swagger-ui .response-col_links, body.swagger-theme-dark .swagger-ui .tab li, body.swagger-theme-dark .swagger-ui .parameter__name, body.swagger-theme-dark .swagger-ui .parameter__type, body.swagger-theme-dark .swagger-ui .parameters-col_description, body.swagger-theme-dark .swagger-ui .opblock-summary-path, body.swagger-theme-dark .swagger-ui .opblock-summary-method, body.swagger-theme-dark .swagger-ui .responses-inner h4, body.swagger-theme-dark .swagger-ui .responses-inner h5 { color:#f8fafc !important; }
            body.swagger-theme-dark .swagger-ui .info p, body.swagger-theme-dark .swagger-ui .info li, body.swagger-theme-dark .swagger-ui .markdown p, body.swagger-theme-dark .swagger-ui .markdown li, body.swagger-theme-dark .swagger-ui .renderedMarkdown p, body.swagger-theme-dark .swagger-ui .renderedMarkdown li, body.swagger-theme-dark .swagger-ui .response-col_description__inner, body.swagger-theme-dark .swagger-ui .parameter__deprecated, body.swagger-theme-dark .swagger-ui .parameter__in, body.swagger-theme-dark .swagger-ui .prop-type, body.swagger-theme-dark .swagger-ui .model, body.swagger-theme-dark .swagger-ui table thead tr td, body.swagger-theme-dark .swagger-ui table thead tr th, body.swagger-theme-dark .swagger-ui table tbody tr td, body.swagger-theme-dark .swagger-ui table tbody tr th, body.swagger-theme-dark .swagger-ui .opblock-description-wrapper p, body.swagger-theme-dark .swagger-ui .opblock-external-docs-wrapper p, body.swagger-theme-dark .swagger-ui .opblock-title_normal p { color:#cbd5e1 !important; }
            body.swagger-theme-dark .swagger-ui .opblock-tag-section { border-bottom:1px solid #334155; }
            body.swagger-theme-dark .swagger-ui .opblock-tag { background:#111827; border-top:1px solid #334155; border-bottom:1px solid #334155; }
            body.swagger-theme-dark .swagger-ui .opblock { background:#111827; border-color:#475569; box-shadow:0 8px 20px rgba(2,6,23,.18); }
            body.swagger-theme-dark .swagger-ui .opblock .opblock-summary { border-color:#475569; }
            body.swagger-theme-dark .swagger-ui .opblock .opblock-section-header { background:#1f2937; border-color:#475569; }
            body.swagger-theme-dark .swagger-ui .opblock.opblock-get { background:rgba(56,189,248,.12); border-color:#38bdf8; }
            body.swagger-theme-dark .swagger-ui .opblock.opblock-post { background:rgba(74,222,128,.12); border-color:#4ade80; }
            body.swagger-theme-dark .swagger-ui .opblock.opblock-put { background:rgba(251,191,36,.12); border-color:#fbbf24; }
            body.swagger-theme-dark .swagger-ui .opblock.opblock-delete { background:rgba(248,113,113,.12); border-color:#f87171; }
            body.swagger-theme-dark .swagger-ui .opblock.opblock-patch { background:rgba(192,132,252,.12); border-color:#c084fc; }
            body.swagger-theme-dark .swagger-ui .btn, body.swagger-theme-dark .swagger-ui select, body.swagger-theme-dark .swagger-ui input[type=text], body.swagger-theme-dark .swagger-ui input[type=password], body.swagger-theme-dark .swagger-ui input[type=search], body.swagger-theme-dark .swagger-ui input[type=email], body.swagger-theme-dark .swagger-ui input[type=file], body.swagger-theme-dark .swagger-ui textarea, body.swagger-theme-dark .swagger-ui .dialog-ux input, body.swagger-theme-dark .swagger-ui .dialog-ux textarea, body.swagger-theme-dark .swagger-ui .dialog-ux select { background:#1f2937 !important; color:#e5e7eb !important; border:1px solid #64748b !important; }
            body.swagger-theme-dark .swagger-ui select option { background:#1f2937; color:#e5e7eb; }
            body.swagger-theme-dark .swagger-ui .btn.execute { background:#3b82f6 !important; color:#fff !important; border-color:#3b82f6 !important; }
            body.swagger-theme-dark .swagger-ui .btn.authorize, body.swagger-theme-dark .swagger-ui .authorize { background:#334155 !important; color:#e5e7eb !important; border-color:#64748b !important; }
            body.swagger-theme-dark .swagger-ui .btn.try-out__btn, body.swagger-theme-dark .swagger-ui .btn.cancel { background:#334155 !important; color:#e5e7eb !important; border-color:#64748b !important; }
            body.swagger-theme-dark .swagger-ui .responses-table, body.swagger-theme-dark .swagger-ui table tbody tr td, body.swagger-theme-dark .swagger-ui table tbody tr th { border-color:#334155 !important; }
            body.swagger-theme-dark .swagger-ui .highlight-code, body.swagger-theme-dark .swagger-ui .microlight, body.swagger-theme-dark .swagger-ui pre, body.swagger-theme-dark .swagger-ui .model-box, body.swagger-theme-dark .swagger-ui .models, body.swagger-theme-dark .swagger-ui section.models, body.swagger-theme-dark .swagger-ui .response-control-media-type__accept-message { background:#0f172a !important; color:#e5e7eb !important; border-color:#334155 !important; }
            body.swagger-theme-dark .swagger-ui .model-box-control:focus, body.swagger-theme-dark .swagger-ui input:focus, body.swagger-theme-dark .swagger-ui select:focus, body.swagger-theme-dark .swagger-ui textarea:focus { outline:none; box-shadow:0 0 0 3px rgba(96,165,250,.18) !important; border-color:#93c5fd !important; }
            body.swagger-theme-dark .swagger-ui .dialog-ux { background:rgba(15,23,42,.6) !important; }
            body.swagger-theme-dark .swagger-ui .dialog-ux .modal-ux { background:linear-gradient(180deg,#1f2937,#111827) !important; border:1px solid #475569 !important; box-shadow:0 24px 60px rgba(2,6,23,.35) !important; }
            body.swagger-theme-dark .swagger-ui .dialog-ux .modal-ux-header, body.swagger-theme-dark .swagger-ui .dialog-ux .modal-ux-content, body.swagger-theme-dark .swagger-ui .dialog-ux .modal-ux-footer { background:transparent !important; border-color:#334155 !important; }
            body.swagger-theme-dark .swagger-ui .dialog-ux .modal-ux-header h3, body.swagger-theme-dark .swagger-ui .dialog-ux .modal-ux-content h4, body.swagger-theme-dark .swagger-ui .dialog-ux .modal-ux-content p, body.swagger-theme-dark .swagger-ui .auth-container h4, body.swagger-theme-dark .swagger-ui .auth-container p, body.swagger-theme-dark .swagger-ui .scope-def, body.swagger-theme-dark .swagger-ui label, body.swagger-theme-dark .swagger-ui .wrapper { color:#e2e8f0 !important; }
            body.swagger-theme-dark .swagger-ui .dialog-ux .auth-container, body.swagger-theme-dark .swagger-ui .dialog-ux .wrapper, body.swagger-theme-dark .swagger-ui .dialog-ux section { background:transparent !important; color:#e2e8f0 !important; }
            body.swagger-theme-dark .swagger-ui .dialog-ux .auth-btn-wrapper .btn-done, body.swagger-theme-dark .swagger-ui .dialog-ux .btn.modal-btn, body.swagger-theme-dark .swagger-ui .dialog-ux .authorize.button, body.swagger-theme-dark .swagger-ui .dialog-ux .close-modal { background:#334155 !important; color:#e5e7eb !important; border:1px solid #64748b !important; }
            body.swagger-theme-dark .swagger-ui .dialog-ux .auth-btn-wrapper .btn-done { background:#3b82f6 !important; color:#fff !important; border-color:#3b82f6 !important; }
            body.swagger-theme-dark .swagger-ui .dialog-ux input::placeholder, body.swagger-theme-dark .swagger-ui .dialog-ux textarea::placeholder { color:#94a3b8 !important; }
            body.swagger-theme-dark .swagger-ui .dialog-ux input:-webkit-autofill,
            body.swagger-theme-dark .swagger-ui .dialog-ux input:-webkit-autofill:hover,
            body.swagger-theme-dark .swagger-ui .dialog-ux input:-webkit-autofill:focus,
            body.swagger-theme-dark .swagger-ui .dialog-ux input:-webkit-autofill:active {
                -webkit-text-fill-color:#e2e8f0 !important;
                box-shadow:0 0 0 1000px #1f2937 inset !important;
                transition:background-color 9999s ease-in-out 0s;
            }
            body.swagger-theme-light .swagger-tag-filter-dialog { background:#ffffff !important; border:1px solid #dbe3f0 !important; box-shadow:0 24px 60px rgba(15,23,42,.12) !important; }
            body.swagger-theme-light .swagger-tag-filter-title { color:#0f172a !important; }
            body.swagger-theme-light .swagger-tag-filter-subtitle, body.swagger-theme-light .swagger-tag-filter-empty { color:#64748b !important; }
            body.swagger-theme-light .swagger-tag-filter-btn, body.swagger-theme-light .swagger-tag-filter-close { background:#ffffff !important; color:#0f172a !important; border-color:#cbd5e1 !important; }
            body.swagger-theme-light .swagger-tag-filter-search { background:#ffffff !important; color:#0f172a !important; border-color:#cbd5e1 !important; }
            body.swagger-theme-light .swagger-tag-filter-item label { color:#0f172a !important; }
            .swagger-ui .download-contents, .swagger-ui .copy-to-clipboard { filter:invert(1) brightness(1.2); }
            .swagger-auth-panel { background:linear-gradient(180deg,#0b1220,#0f172a); border:1px solid #233047; border-radius:14px; padding:18px; margin-bottom:12px; color:#e2e8f0; box-shadow:0 10px 30px rgba(2,6,23,.35); }
            .swagger-auth-panel * { box-sizing:border-box; font-family:Inter,Segoe UI,Arial,sans-serif; }
            .swagger-auth-top { display:flex; justify-content:space-between; align-items:center; gap:10px; margin-bottom:10px; }
            .swagger-auth-grid { display:grid; gap:10px; grid-template-columns:1fr 1fr; }
            .swagger-auth-grid.full { grid-template-columns:1fr; }
            .swagger-auth-title { font-size:15px; font-weight:700; margin:0 0 10px 0; color:#f8fafc; letter-spacing:.2px; }
            .swagger-auth-subtitle { font-size:11px; color:#94a3b8; margin-top:-4px; margin-bottom:10px; }
            .swagger-auth-pill { display:none; padding:6px 10px; border-radius:999px; background:#1d4ed8; color:#dbeafe; font-size:11px; font-weight:600; white-space:nowrap; }
            .swagger-auth-pill.show { display:inline-flex; }
            .swagger-auth-panel label { font-size:11px; color:#94a3b8; display:block; margin-bottom:4px; }
            .swagger-auth-panel input,.swagger-auth-panel select { width:100%; padding:10px 11px; border-radius:10px; border:1px solid #334155; background:#0b1220 !important; color:#e2e8f0 !important; -webkit-text-fill-color:#e2e8f0 !important; caret-color:#e2e8f0 !important; }
            .swagger-auth-panel input[type="password"] { letter-spacing:.3px; }
            .swagger-auth-panel input:-webkit-autofill,
            .swagger-auth-panel input:-webkit-autofill:hover,
            .swagger-auth-panel input:-webkit-autofill:focus,
            .swagger-auth-panel input:-webkit-autofill:active {
                -webkit-text-fill-color:#e2e8f0 !important;
                box-shadow:0 0 0 1000px #0b1220 inset !important;
                transition:background-color 9999s ease-in-out 0s;
            }
            .swagger-auth-panel input:focus,.swagger-auth-panel select:focus { outline:none; border-color:#3b82f6; box-shadow:0 0 0 3px rgba(59,130,246,.2); }
            .swagger-auth-actions { margin-top:10px; display:flex; gap:8px; flex-wrap:wrap; }
            .swagger-auth-btn { border:none; border-radius:10px; padding:9px 13px; font-size:12px; font-weight:600; cursor:pointer; }
            .swagger-auth-btn:hover { filter:brightness(1.08); }
            .swagger-auth-btn.primary { background:#2563eb; color:#fff; }
            .swagger-auth-btn.secondary { background:#334155; color:#fff; }
            .swagger-auth-btn.success { background:#16a34a; color:#fff; }
            .swagger-auth-btn.danger { background:#dc2626; color:#fff; }
            .swagger-auth-status { margin-top:10px; padding:8px 10px; border-radius:8px; font-size:12px; display:none; }
            .swagger-auth-status.show { display:block; }
            .swagger-auth-status.info { background:#1e293b; color:#cbd5e1; }
            .swagger-auth-status.success { background:#14532d; color:#bbf7d0; }
            .swagger-auth-status.error { background:#7f1d1d; color:#fecaca; }
            .swagger-auth-meta { margin-top:8px; font-size:11px; color:#93c5fd; }
            .swagger-auth-token { margin-top:8px; max-height:72px; overflow:auto; border-radius:8px; background:#020617; padding:8px; font-size:10px; word-break:break-all; display:none; }
            .swagger-auth-token.show { display:block; }
            .swagger-tag-filter-trigger-wrap { display:flex; align-items:center; }
            .swagger-tag-filter-open-btn { border:1px solid #2563eb; background:#2563eb; color:#fff; border-radius:10px; padding:10px 14px; font-size:13px; font-weight:600; cursor:pointer; box-shadow:0 8px 20px rgba(37,99,235,.18); }
            .swagger-tag-filter-open-btn:hover { filter:brightness(1.06); }
            .swagger-tag-filter-open-btn .count { margin-left:8px; background:rgba(255,255,255,.18); border-radius:999px; padding:2px 8px; font-size:11px; }
            .swagger-tag-filter-modal { position:fixed; inset:0; z-index:10000; display:none; align-items:center; justify-content:center; padding:24px; }
            .swagger-tag-filter-modal.show { display:flex; }
            .swagger-tag-filter-backdrop { position:absolute; inset:0; background:rgba(15,23,42,.55); backdrop-filter:blur(2px); }
            .swagger-tag-filter-dialog { position:relative; width:min(880px, 100%); max-height:min(80vh, 760px); overflow:hidden; border-radius:16px; background:linear-gradient(180deg,#0f172a,#111827); border:1px solid #334155; box-shadow:0 24px 60px rgba(2,6,23,.55); display:flex; flex-direction:column; }
            .swagger-tag-filter { padding:18px; }
            .swagger-tag-filter * { box-sizing:border-box; font-family:Inter,Segoe UI,Arial,sans-serif; }
            .swagger-tag-filter-head { display:flex; justify-content:space-between; align-items:flex-start; gap:12px; margin-bottom:12px; }
            .swagger-tag-filter-title { margin:0; font-size:18px; font-weight:700; color:#f8fafc; }
            .swagger-tag-filter-subtitle { margin:4px 0 0 0; font-size:12px; color:#94a3b8; }
            .swagger-tag-filter-actions { display:flex; gap:8px; flex-wrap:wrap; }
            .swagger-tag-filter-btn { border:1px solid #475569; background:#1e293b; color:#e2e8f0; border-radius:8px; padding:7px 10px; font-size:12px; cursor:pointer; }
            .swagger-tag-filter-btn:hover { background:#334155; border-color:#60a5fa; }
            .swagger-tag-filter-close { border:1px solid #475569; background:#1e293b; color:#e2e8f0; border-radius:8px; padding:7px 10px; font-size:12px; cursor:pointer; }
            .swagger-tag-filter-toolbar { display:flex; gap:10px; align-items:center; justify-content:space-between; margin-bottom:12px; }
            .swagger-tag-filter-search { width:100%; padding:10px 12px; border-radius:10px; border:1px solid #475569; background:#0b1220; color:#e2e8f0; }
            .swagger-tag-filter-grid-wrap { overflow:auto; padding-right:4px; }
            .swagger-tag-filter-grid { display:grid; grid-template-columns:repeat(auto-fill,minmax(220px,1fr)); gap:8px 14px; }
            .swagger-tag-filter-item { display:flex; align-items:center; gap:8px; min-height:28px; }
            .swagger-tag-filter-item input { margin:0; }
            .swagger-tag-filter-item label { font-size:13px; color:#e2e8f0; cursor:pointer; user-select:none; }
            .swagger-tag-filter-empty { font-size:12px; color:#94a3b8; display:none; padding-top:8px; }
            @media (max-width:900px){ .swagger-auth-grid { grid-template-columns:1fr; } .swagger-auth-top { flex-direction:column; align-items:flex-start; } }
        `;
        document.head.appendChild(style);
    }

    function normalizeTagName(name) {
        return (name || '').trim();
    }

    function loadTagFilterState() {
        try {
            const raw = localStorage.getItem(CONFIG.tagFilterStorageKey);
            if (!raw) return null;
            const parsed = JSON.parse(raw);
            return Array.isArray(parsed) ? parsed.map(normalizeTagName) : null;
        } catch {
            return null;
        }
    }

    function loadTheme() {
        try {
            return localStorage.getItem(CONFIG.themeStorageKey) || CONFIG.defaultTheme;
        } catch {
            return CONFIG.defaultTheme;
        }
    }

    function saveTheme(theme) {
        try {
            localStorage.setItem(CONFIG.themeStorageKey, theme);
        } catch { }
    }

    function applyTheme(theme) {
        const mode = theme === 'dark' ? 'dark' : 'light';
        document.body.classList.toggle('swagger-theme-light', mode === 'light');
        document.body.classList.toggle('swagger-theme-dark', mode === 'dark');
        if (themeToggleButton) {
            themeToggleButton.textContent = mode === 'dark' ? '☀ Light' : '🌙 Dark';
        }
        if (mode === 'light') {
            document.body.classList.remove('swagger-theme-dark');
        }
        saveTheme(mode);
    }

    function toggleTheme() {
        applyTheme(document.body.classList.contains('swagger-theme-light') ? 'dark' : 'light');
    }

    function saveTagFilterState(selectedTags) {
        try {
            localStorage.setItem(CONFIG.tagFilterStorageKey, JSON.stringify(Array.from(selectedTags)));
        } catch { }
    }

    function getSwaggerTagSections() {
        return Array.from(document.querySelectorAll('.swagger-ui .opblock-tag-section'));
    }

    function getAvailableSwaggerTags() {
        return getSwaggerTagSections()
            .map(getSectionTagName)
            .filter(Boolean)
            .filter((tag, index, all) => all.indexOf(tag) === index);
    }

    function getSelectedTagsFromModal() {
        if (!tagFilterModal) return [];
        return Array.from(tagFilterModal.querySelectorAll('input[type="checkbox"][data-tag]'))
            .filter(x => x.checked)
            .map(x => normalizeTagName(x.dataset.tag));
    }

    function updateTagFilterButtonCount() {
        if (!tagFilterButton) return;
        const selectedCount = tagFilterModal
            ? Array.from(tagFilterModal.querySelectorAll('input[type="checkbox"][data-tag]')).filter(x => x.checked).length
            : 0;
        const totalCount = getAvailableSwaggerTags().length;
        const countEl = tagFilterButton.querySelector('.count');
        if (countEl) {
            countEl.textContent = `${selectedCount}/${totalCount}`;
        }
    }

    function applyTagVisibility() {
        if (!tagFilterModal) return;

        const selectedTags = new Set(getSelectedTagsFromModal());

        saveTagFilterState(selectedTags);

        getSwaggerTagSections().forEach(section => {
            const tagName = normalizeTagName(getSectionTagName(section));
            section.style.display = selectedTags.has(tagName) ? '' : 'none';
        });

        updateTagFilterButtonCount();
    }

    function buildTagFilterItems(tags) {
        if (!tagFilterModal) return;

        const storedSelection = loadTagFilterState();
        const currentSelection = getSelectedTagsFromModal();
        const initialSelection = currentSelection.length > 0
            ? new Set(currentSelection)
            : (storedSelection ? new Set(storedSelection) : new Set(tags));

        const container = tagFilterModal.querySelector('.swagger-tag-filter-grid');
        const empty = tagFilterModal.querySelector('.swagger-tag-filter-empty');
        container.innerHTML = '';

        tags.forEach((tag, index) => {
            const item = document.createElement('div');
            item.className = 'swagger-tag-filter-item';

            const checkbox = document.createElement('input');
            checkbox.type = 'checkbox';
            checkbox.id = `swagger-tag-filter-${index}`;
            checkbox.dataset.tag = tag;
            checkbox.checked = initialSelection.has(tag);
            checkbox.addEventListener('change', applyTagVisibility);

            const label = document.createElement('label');
            label.setAttribute('for', checkbox.id);
            label.textContent = tag;

            item.appendChild(checkbox);
            item.appendChild(label);
            container.appendChild(item);
        });

        empty.style.display = tags.length === 0 ? 'block' : 'none';
        applyTagVisibility();
    }

    function syncTagFilterItems(tags) {
        if (!tagFilterModal) return;

        const normalizedTags = tags.map(normalizeTagName);
        const key = normalizedTags.slice().sort().join('|');
        if (key === lastRenderedTagsKey && tagFilterModal.querySelectorAll('input[type="checkbox"][data-tag]').length === normalizedTags.length) {
            applyTagVisibility();
            return;
        }

        lastRenderedTagsKey = key;
        buildTagFilterItems(normalizedTags);
    }

    function filterTagFilterItems(searchTerm) {
        if (!tagFilterModal) return;
        const value = (searchTerm || '').trim().toLowerCase();
        const items = Array.from(tagFilterModal.querySelectorAll('.swagger-tag-filter-item'));
        let visibleCount = 0;

        items.forEach(item => {
            const label = item.querySelector('label')?.textContent?.toLowerCase() ?? '';
            const visible = !value || label.includes(value);
            item.style.display = visible ? '' : 'none';
            if (visible) visibleCount += 1;
        });

        const empty = tagFilterModal.querySelector('.swagger-tag-filter-empty');
        empty.style.display = visibleCount === 0 ? 'block' : 'none';
    }

    function openTagFilterModal() {
        if (!tagFilterModal) return;
        tagFilterModal.classList.add('show');
        tagFilterModal.querySelector('.swagger-tag-filter-search')?.focus();
    }

    function closeTagFilterModal() {
        if (!tagFilterModal) return;
        tagFilterModal.classList.remove('show');
    }

    function ensureTagFilterPanel() {
        const swaggerContainer = document.querySelector('.swagger-ui .wrapper');
        if (!swaggerContainer) return;

        const authorizeButton = document.querySelector('.swagger-ui .topbar .download-url-wrapper + div .authorize, .swagger-ui .topbar .authorize, .swagger-ui .scheme-container .authorize');

        if (!tagFilterHost) {
            const triggerWrap = document.createElement('div');
            triggerWrap.className = 'swagger-tag-filter-trigger-wrap';
            triggerWrap.innerHTML = `<button type="button" class="swagger-tag-filter-open-btn">Filter Controllers <span class="count">0/0</span></button><button type="button" class="swagger-tag-filter-open-btn swagger-theme-toggle-btn" style="margin-left:8px;">Dark Mode</button>`;
            tagFilterHost = triggerWrap;
            tagFilterButton = triggerWrap.querySelector('.swagger-tag-filter-open-btn');
            tagFilterButton.addEventListener('click', openTagFilterModal);
            themeToggleButton = triggerWrap.querySelector('.swagger-theme-toggle-btn');
            themeToggleButton.addEventListener('click', toggleTheme);
        }

        if (authorizeButton?.parentElement && tagFilterHost?.parentElement !== authorizeButton.parentElement) {
            authorizeButton.parentElement.insertBefore(tagFilterHost, authorizeButton);
            tagFilterHost.style.marginRight = '8px';
        } else if (!tagFilterHost?.parentElement) {
            const topbar = swaggerContainer.querySelector('.information-container');
            if (topbar?.parentElement) {
                topbar.parentElement.insertBefore(tagFilterHost, topbar.nextSibling);
            } else {
                swaggerContainer.insertBefore(tagFilterHost, swaggerContainer.firstChild);
            }
        }

        if (!tagFilterModal) {
            tagFilterModal = document.createElement('div');
            tagFilterModal.className = 'swagger-tag-filter-modal';
            tagFilterModal.innerHTML = `
                <div class="swagger-tag-filter-backdrop" data-action="close"></div>
                <div class="swagger-tag-filter-dialog" role="dialog" aria-modal="true" aria-label="Filter Controllers">
                    <section class="swagger-tag-filter">
                        <div class="swagger-tag-filter-head">
                            <div>
                                <h3 class="swagger-tag-filter-title">Filter Controllers</h3>
                                <p class="swagger-tag-filter-subtitle">Choose which controllers should remain visible in Swagger UI.</p>
                            </div>
                            <button type="button" class="swagger-tag-filter-close" data-action="close">Close</button>
                        </div>
                        <div class="swagger-tag-filter-toolbar">
                            <input type="text" class="swagger-tag-filter-search" placeholder="Search controllers..." />
                            <div class="swagger-tag-filter-actions">
                                <button type="button" class="swagger-tag-filter-btn" data-action="select-all">Select All</button>
                                <button type="button" class="swagger-tag-filter-btn" data-action="clear-all">Clear All</button>
                            </div>
                        </div>
                        <div class="swagger-tag-filter-grid-wrap">
                            <div class="swagger-tag-filter-grid"></div>
                            <div class="swagger-tag-filter-empty">No matching controllers found.</div>
                        </div>
                    </section>
                </div>
            `;

            document.body.appendChild(tagFilterModal);

            tagFilterModal.querySelector('[data-action="select-all"]')?.addEventListener('click', () => {
                tagFilterModal.querySelectorAll('input[type="checkbox"][data-tag]').forEach(x => { x.checked = true; });
                applyTagVisibility();
            });

            tagFilterModal.querySelector('[data-action="clear-all"]')?.addEventListener('click', () => {
                tagFilterModal.querySelectorAll('input[type="checkbox"][data-tag]').forEach(x => { x.checked = false; });
                applyTagVisibility();
            });

            tagFilterModal.querySelector('.swagger-tag-filter-search')?.addEventListener('input', e => {
                filterTagFilterItems(e.target.value);
            });

            tagFilterModal.querySelectorAll('[data-action="close"]').forEach(el => {
                el.addEventListener('click', closeTagFilterModal);
            });

            document.addEventListener('keydown', e => {
                if (e.key === 'Escape' && tagFilterModal?.classList.contains('show')) {
                    closeTagFilterModal();
                }
            });
        }

        syncTagFilterItems(getAvailableSwaggerTags());
        updateTagFilterButtonCount();
        applyTheme(loadTheme());
    }

    function getTagOrderIndex(name) {
        const index = TAG_ORDER.indexOf((name || '').trim());
        return index === -1 ? Number.MAX_SAFE_INTEGER : index;
    }

    function getSectionTagName(section) {
        const button = section.querySelector('.opblock-tag');
        return button ? button.textContent.trim() : '';
    }

    function reorderSwaggerTags() {
        const sections = Array.from(document.querySelectorAll('.swagger-ui .opblock-tag-section'));
        if (sections.length === 0) return;

        const parent = sections[0].parentElement;
        if (!parent) return;

        const sorted = sections.slice().sort((a, b) => {
            const aName = getSectionTagName(a);
            const bName = getSectionTagName(b);
            const aIndex = getTagOrderIndex(aName);
            const bIndex = getTagOrderIndex(bName);

            if (aIndex !== bIndex) return aIndex - bIndex;
            return aName.localeCompare(bName);
        });

        const isAlreadyOrdered = sections.every((section, index) => section === sorted[index]);
        if (!isAlreadyOrdered) {
            sorted.forEach(section => parent.appendChild(section));
        }

        ensureTagFilterPanel();
    }

    function observeSwaggerTagOrder() {
        let reorderTimer = null;
        const shouldReorder = mutations => mutations.some(mutation =>
            Array.from(mutation.addedNodes).some(node =>
                node instanceof HTMLElement &&
                (node.classList?.contains('opblock-tag-section') || node.querySelector?.('.opblock-tag-section'))));

        const scheduleReorder = mutations => {
            if (mutations && !shouldReorder(mutations)) return;
            if (reorderTimer) clearTimeout(reorderTimer);
            reorderTimer = setTimeout(() => reorderSwaggerTags(), 50);
        };

        const observer = new MutationObserver(scheduleReorder);
        const swaggerUiRoot = document.querySelector('.swagger-ui') || document.body;
        observer.observe(swaggerUiRoot, { childList: true, subtree: true });

        reorderSwaggerTags();
        setTimeout(reorderSwaggerTags, 200);
        setTimeout(reorderSwaggerTags, 800);
    }

    function findModal(node) {
        if (!node) return null;
        if (node.classList?.contains('dialog-ux')) return node;
        return node.querySelector?.('.dialog-ux') || null;
    }

    function buildPanel(modalRoot) {
        const panel = document.createElement('div');
        panel.className = 'swagger-auth-panel';

        const versionOptions = CONFIG.apiVersions
            .map(v => `<option value="${v}" ${v === loadVersion() ? 'selected' : ''}>${v.toUpperCase()}</option>`)
            .join('');

        panel.innerHTML = `
            <div class="swagger-auth-top">
                <div>
                    <h3 class="swagger-auth-title">Authentication Console</h3>
                    <div class="swagger-auth-subtitle">Securely sign in and authorize Swagger requests</div>
                </div>
                <div id="sw-auth-pill" class="swagger-auth-pill"></div>
            </div>
            <div class="swagger-auth-grid">
                <div>
                    <label>API Version</label>
                    <select id="sw-auth-version">${versionOptions}</select>
                </div>
                <div>
                    <label>Phone Number</label>
                    <input id="sw-auth-phone" type="text" placeholder="98XXXXXXXX" autocomplete="username" />
                </div>
            </div>
            <div class="swagger-auth-grid" style="margin-top:8px;">
                <div>
                    <label>Password</label>
                    <input id="sw-auth-password" type="password" placeholder="Password" autocomplete="current-password" />
                </div>
                <div id="sw-role-wrap" style="display:none;">
                    <label>Select Role</label>
                    <select id="sw-auth-role"></select>
                </div>
            </div>
            <div class="swagger-auth-actions">
                <button id="sw-login" class="swagger-auth-btn primary" type="button">Login</button>
                <button id="sw-select-role" class="swagger-auth-btn success" type="button" style="display:none;">Select Role</button>
                <button id="sw-refresh" class="swagger-auth-btn secondary" type="button" style="display:none;">Refresh</button>
                <button id="sw-copy" class="swagger-auth-btn secondary" type="button" style="display:none;">Copy Token</button>
                <button id="sw-logout" class="swagger-auth-btn danger" type="button" style="display:none;">Logout</button>
            </div>
            <div id="sw-auth-status" class="swagger-auth-status"></div>
            <div id="sw-auth-meta" class="swagger-auth-meta"></div>
            <pre id="sw-auth-token" class="swagger-auth-token"></pre>
        `;

        const target = modalRoot.querySelector('.modal-contents, .wrapper') || modalRoot;
        target.insertBefore(panel, target.firstChild);

        const el = {
            version: panel.querySelector('#sw-auth-version'),
            phone: panel.querySelector('#sw-auth-phone'),
            password: panel.querySelector('#sw-auth-password'),
            roleWrap: panel.querySelector('#sw-role-wrap'),
            role: panel.querySelector('#sw-auth-role'),
            login: panel.querySelector('#sw-login'),
            selectRole: panel.querySelector('#sw-select-role'),
            refresh: panel.querySelector('#sw-refresh'),
            copy: panel.querySelector('#sw-copy'),
            logout: panel.querySelector('#sw-logout'),
            status: panel.querySelector('#sw-auth-status'),
            meta: panel.querySelector('#sw-auth-meta'),
            token: panel.querySelector('#sw-auth-token'),
            pill: panel.querySelector('#sw-auth-pill')
        };

        function setStatus(message, type = 'info') {
            el.status.textContent = message || '';
            el.status.className = `swagger-auth-status ${message ? 'show' : ''} ${type}`;
        }

        function setDebugTokenMissing(json) {
            const data = getApiData(json);
            const dataKeys = data && typeof data === 'object' ? Object.keys(data).join(', ') : 'none';
            const topKeys = json && typeof json === 'object' ? Object.keys(json).join(', ') : 'none';
            setStatus(`Token missing in response. Data keys: [${dataKeys}] Top keys: [${topKeys}]`, 'error');
            console.warn('[swagger-auth] Token missing. Raw response:', json);
        }

        function setTokenPreview(token) {
            if (!token) {
                el.token.textContent = '';
                el.token.classList.remove('show');
                return;
            }
            el.token.textContent = token;
            el.token.classList.add('show');
        }

        function setAuthButtons(isAuthenticated) {
            el.refresh.style.display = isAuthenticated ? 'inline-block' : 'none';
            el.copy.style.display = isAuthenticated ? 'inline-block' : 'none';
            el.logout.style.display = isAuthenticated ? 'inline-block' : 'none';
        }

        function updateMeta(expiresAt) {
            if (!expiresAt) {
                el.meta.textContent = '';
                return;
            }
            const remaining = Math.max(0, Math.floor((expiresAt - Date.now()) / 1000));
            const m = Math.floor(remaining / 60);
            const s = remaining % 60;
            el.meta.textContent = `Token expires in ${m}m ${s}s`;
        }

        function setRolePill(tokenData) {
            const role = pickFirst(tokenData, PATHS.roleType);
            const schoolName = pickFirst(tokenData, PATHS.schoolName);
            if (!role && !schoolName) {
                el.pill.textContent = '';
                el.pill.classList.remove('show');
                return;
            }

            el.pill.textContent = schoolName ? `${role} • ${schoolName}` : `${role}`;
            el.pill.classList.add('show');
        }

        function setRoleSelection(data) {
            const requiresRoleSelection = !!pickFirst(data, PATHS.requiresRoleSelection);
            const temporaryToken = pickFirst(data, PATHS.temporaryToken);
            const roles = pickFirst(data, PATHS.roles);
            const normalizedRoles = Array.isArray(roles) ? roles : [];

            if (!requiresRoleSelection || !temporaryToken || normalizedRoles.length === 0) {
                el.roleWrap.style.display = 'none';
                el.selectRole.style.display = 'none';
                return;
            }

            el.role.innerHTML = normalizedRoles
                .map(r => {
                    const roleValue = r.RoleType ?? r.roleType;
                    const schoolName = r.SchoolName ?? r.schoolName;
                    const roleText = `${roleValue}${schoolName ? ` - ${schoolName}` : ''}`;
                    return `<option value="${roleValue}">${roleText}</option>`;
                })
                .join('');

            const session = loadSession() || {};
            session.temporaryToken = temporaryToken;
            saveSession(session);

            el.roleWrap.style.display = 'block';
            el.selectRole.style.display = 'inline-block';
            setStatus('Multiple roles found. Select one role to continue.', 'info');
        }

        function applyTokens(tokenData) {
            const accessToken = pickFirst(tokenData, PATHS.token);
            const refreshToken = pickFirst(tokenData, PATHS.refreshToken);
            const expiresAt = getAccessExpiryMs(tokenData);

            if (!accessToken) {
                setStatus('Token missing in response payload.', 'error');
                return;
            }

            authorizeWithToken(accessToken);
            saveSession({ token: accessToken, refreshToken, expiresAt, temporaryToken: null });

            setAuthButtons(true);
            setTokenPreview(accessToken);
            setRolePill(tokenData);
            updateMeta(expiresAt);
            setStatus('Authenticated successfully.', 'success');

            if (refreshToken && expiresAt) {
                scheduleAutoRefresh(expiresAt, doRefresh);
            }

            el.roleWrap.style.display = 'none';
            el.selectRole.style.display = 'none';
        }

        async function doLogin() {
            setStatus('Logging in...', 'info');
            const payload = {
                phoneNumber: (el.phone.value || '').trim(),
                password: el.password.value || ''
            };

            const { res, json } = await postJson(endpoint(CONFIG.loginEndpointTemplate), payload);
            if (!res.ok) {
                setStatus(parseError(json, res), 'error');
                return;
            }

            const roleSelectionPayload = resolveRoleSelectionPayload(json);
            if (roleSelectionPayload) {
                setRoleSelection(roleSelectionPayload);
                return;
            }

            const tokenPayload = resolveTokenPayload(json);
            if (!tokenPayload) {
                setDebugTokenMissing(json);
                return;
            }

            applyTokens(tokenPayload);
        }

        async function doSelectRole() {
            const session = loadSession();
            const temporaryToken = session?.temporaryToken;
            if (!temporaryToken) {
                setStatus('Temporary token missing. Login again.', 'error');
                return;
            }

            setStatus('Selecting role...', 'info');
            const payload = {
                temporaryToken,
                roleType: isNaN(Number(el.role.value)) ? el.role.value : Number(el.role.value)
            };

            const { res, json } = await postJson(endpoint(CONFIG.selectRoleEndpointTemplate), payload);
            if (!res.ok) {
                setStatus(parseError(json, res), 'error');
                return;
            }

            const tokenPayload = resolveTokenPayload(json);
            if (!tokenPayload) {
                setDebugTokenMissing(json);
                return;
            }

            applyTokens(tokenPayload);
        }

        async function doRefresh() {
            const session = loadSession();
            if (!session?.refreshToken) {
                setStatus('No refresh token available.', 'error');
                return;
            }

            const { res, json } = await postJson(endpoint(CONFIG.refreshEndpointTemplate), { refreshToken: session.refreshToken });
            if (!res.ok) {
                setStatus(parseError(json, res), 'error');
                if (res.status === 401 || res.status === 403) doLogout();
                return;
            }

            const tokenPayload = resolveTokenPayload(json);
            if (!tokenPayload) {
                setDebugTokenMissing(json);
                return;
            }

            applyTokens(tokenPayload);
            setStatus('Token refreshed.', 'success');
        }

        async function doLogout() {
            const session = loadSession();
            if (session?.refreshToken && session?.token) {
                await postJson(endpoint(CONFIG.logoutEndpointTemplate), { refreshToken: session.refreshToken }, session.token);
            }

            clearSession();
            deAuthorize();
            el.roleWrap.style.display = 'none';
            el.selectRole.style.display = 'none';
            setAuthButtons(false);
            setTokenPreview(null);
            setRolePill(null);
            el.meta.textContent = '';
            setStatus('Logged out.', 'info');
        }

        function restoreSession() {
            const session = loadSession();
            if (!session?.token) return;

            authorizeWithToken(session.token);
            setAuthButtons(true);
            setTokenPreview(session.token);
            updateMeta(session.expiresAt);

            if (isNearExpiry(session.expiresAt) && session.refreshToken) {
                doRefresh();
            } else if (session.refreshToken && session.expiresAt) {
                scheduleAutoRefresh(session.expiresAt, doRefresh);
            }
        }

        el.version.addEventListener('change', () => {
            saveVersion(el.version.value);
            setStatus(`Version set to ${el.version.value.toUpperCase()}`, 'info');
        });

        el.login.addEventListener('click', doLogin);
        el.selectRole.addEventListener('click', doSelectRole);
        el.refresh.addEventListener('click', doRefresh);
        el.logout.addEventListener('click', doLogout);

        el.copy.addEventListener('click', async () => {
            const session = loadSession();
            if (!session?.token) return;
            try {
                await navigator.clipboard.writeText(session.token);
                setStatus('Token copied to clipboard.', 'success');
            } catch {
                setStatus('Failed to copy token.', 'error');
            }
        });

        [el.phone, el.password].forEach(x => x.addEventListener('keydown', e => {
            if (e.key !== 'Enter') return;
            e.preventDefault();
            doLogin();
        }));

        setTimeout(restoreSession, 100);
    }

    function ensurePanel(modalRoot) {
        if (!modalRoot || modalRoot.querySelector('.swagger-auth-panel')) return;
        buildPanel(modalRoot);
    }

    function observeModal() {
        const observer = new MutationObserver(mutations => {
            for (const mutation of mutations) {
                for (const node of mutation.addedNodes) {
                    if (!(node instanceof HTMLElement)) continue;
                    const modal = findModal(node);
                    if (modal) ensurePanel(modal);
                }
            }
        });
        observer.observe(document.body, { childList: true, subtree: true });
    }

    function hookAuthorizeButton() {
        document.addEventListener('click', e => {
            const target = e.target;
            if (!target) return;
            if (target.matches('button.authorize') || target.closest('button.authorize')) {
                setTimeout(() => document.querySelectorAll('.dialog-ux').forEach(ensurePanel), 70);
                setTimeout(() => document.querySelectorAll('.dialog-ux').forEach(ensurePanel), 250);
            }
        });
    }

    function init() {
        addStyles();
        observeModal();
        hookAuthorizeButton();
        observeSwaggerTagOrder();
        document.querySelectorAll('.dialog-ux').forEach(ensurePanel);
    }

    if (document.readyState === 'loading') {
        document.addEventListener('DOMContentLoaded', init);
    } else {
        init();
    }
})();
