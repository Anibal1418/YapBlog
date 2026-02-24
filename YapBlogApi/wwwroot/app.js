/**
 * OBJETO DE ESTADO GLOBAL (State)
 * Propósito: Centralizar todos los datos volátiles de la aplicación para asegurar coherencia entre vistas.
 * ¿Por qué?: Permite que diferentes funciones accedan al usuario actual, posts cargados o filtros sin repetir llamadas a la API.
 */
const state = {
    // Recupera la sesión persistente del usuario desde localStorage si existe.
    currentUser: JSON.parse(localStorage.getItem('yapUser')) || null,
    posts: [],          // Almacena los artículos del feed actual.
    currentPost: null,  // Referencia al artículo que se está leyendo o editando.
    currentPage: 1,     // Control para la paginación del feed.
    totalPages: 1,      // Límite máximo de páginas calculado por el servidor.
    searchQuery: '',    // Texto de búsqueda activa en el navbar.
    filterTag: null,    // Etiqueta de filtrado seleccionada.
    availableTags: null, // Caché de etiquetas disponibles para evitar llamadas extra a la API.
    reports: [],        // Lista de reportes para la vista de administración.
    pendingAction: null // Usado para guardar el estado de una acción que requiere confirmación (ej. borrar).
};

/**
 * REFERENCIAS AL DOM (Data Object Model)
 * Propósito: Centralizar el acceso a los elementos HTML para evitar duplicación de código y facilitar mantenimientos.
 * ¿Por qué?: Mejora la velocidad de desarrollo; si un ID cambia en el HTML, solo se actualiza aquí una vez.
 */
const dom = {
    // Helper para obtener todas las secciones que actúan como "páginas" dentro de los Modals o Main.
    getViews: () => document.querySelectorAll('.view'),

    // Contenedores principales de contenido
    postsContainer: document.getElementById('posts-container'),
    paginationContainer: document.getElementById('pagination-container'),
    paginationContainerTop: document.getElementById('pagination-container-top'),

    // Elementos de la vista de lectura (Post Detail)
    detailTitle: document.getElementById('post-detail-title'),
    detailMeta: document.getElementById('post-detail-meta'),
    detailBody: document.getElementById('post-detail-body'),

    // [CÓDIGO RESIDUAL] detailLikes se mantiene por retrocompatibilidad, aunque fue reemplazado por Reactions en V34.
    detailLikes: document.getElementById('post-detail-likes'),

    // Comentarios y Notificaciones
    commentsList: document.getElementById('comments-display-list'),
    commentCountBadge: document.getElementById('comment-count-badge'),
    commentInput: document.getElementById('comment-text-input'),
    notifBadge: document.getElementById('notif-badge'),
    notifItems: document.getElementById('notif-items'),
    notifEmpty: document.getElementById('notif-empty'),

    // Navegación y Perfiles
    authSection: document.getElementById('auth-section'),
    searchInput: document.getElementById('search-input'),
    filterTagSelect: document.getElementById('filter-tag-select'),
    navItemCreate: document.getElementById('nav-item-create'),
    navItemAdmin: document.getElementById('nav-item-admin'),

    // Formularios y Edición
    createForm: document.getElementById('create-post-form-element'),
    editForm: document.getElementById('edit-post-form-element'),
    reportForm: document.getElementById('report-form'),
    btnSaveProfile: document.getElementById('btn-save-profile'),

    // Inputs del perfil
    profileNameInput: document.getElementById('input-profile-name'),
    profileEmailInput: document.getElementById('input-profile-email'),
    profileBioInput: document.getElementById('input-profile-bio'),
    profileAvatarInput: document.getElementById('input-profile-avatar'),

    // Otros controles específicos de interacción
    btnBookmarkPost: document.getElementById('btn-bookmark-post'),
    btnOpenReport: document.getElementById('btn-open-report'),
    btnSubmitComment: document.getElementById('btn-submit-comment'),

    // Contenedores de etiquetas y reacciones dinámicas
    createTagsContainer: document.getElementById('create-tags-container'),
    editTagsContainer: document.getElementById('edit-tags-container'),
    reactionsContainer: document.getElementById('post-reactions-container'),
    votingContainer: document.getElementById('post-voting-container'),
};

/**
 * CLIENTE API (Wrapper de Fetch)
 * Propósito: Simplificar las llamadas al servidor centralizando el manejo de errores y cabeceras JSON.
 * ¿Por qué?: Evita repetir la lógica de 'fetch', 'headers' y 'response.json()' en cada parte de la app.
 */
const api = {
    // GET: Obtiene datos del servidor.
    async get(url) {
        const response = await fetch(url);
        if (!response.ok) throw new Error(`API Error: ${response.statusText}`);
        return response.json();
    },
    // POST: Envía nuevos datos o realiza acciones (ej. login, react).
    async post(url, data) {
        const response = await fetch(url, {
            method: 'POST',
            headers: { 'Content-Type': 'application/json' },
            body: JSON.stringify(data)
        });
        if (!response.ok) throw new Error(`API Error: ${response.statusText}`);
        const text = await response.text();
        // Maneja respuestas vacías (204 No Content) devolviendo un objeto vacío.
        return text ? JSON.parse(text) : {};
    },
    // PUT: Actualiza recursos existentes (ej. actualizar perfil o historia).
    async put(url, data) {
        const response = await fetch(url, {
            method: 'PUT',
            headers: { 'Content-Type': 'application/json' },
            body: JSON.stringify(data)
        });
        if (!response.ok) throw new Error(`API Error: ${response.statusText}`);
        return response.json();
    }
};

/**
 * ENRUTADOR CLIENTE (Hash-based Router)
 * Propósito: Gestionar la navegación en una aplicación de una sola página (SPA).
 * ¿Por qué?: Permite al usuario usar los botones 'Atrás' y 'Adelante' del navegador sin recargar la página completa.
 */
const router = {
    // Mapa de rutas estáticas.
    routes: {
        '#/home': () => app.loadFeed(1),
        '#/post/': (id) => app.viewPost(id),
        '#/create': () => app.showCreate(),
        '#/profile': () => app.showProfile(),
        '#/admin': () => app.showAdmin(),
    },

    // Inicializa el sistema de escucha del cambio de URL (hash).
    init() {
        window.addEventListener('hashchange', () => this.handleRoute());
        const hash = window.location.hash;
        // Si no hay ruta inicial, redirige al feed principal.
        if (!hash || hash === '#/' || hash === '#/home') {
            window.location.hash = '#/home';
            app.loadFeed(1);
        } else {
            this.handleRoute();
        }
    },

    // Parsea la URL y decide qué función de la aplicación ejecutar.
    handleRoute() {
        const hash = window.location.hash;

        // Manejo de rutas dinámicas / jerárquicas (Ej: #/post/guid-identificador)
        if (hash.startsWith('#/post/')) {
            const id = hash.replace('#/post/', '');
            if (id) { this.routes['#/post/'](id); return; }
        }
        if (hash.startsWith('#/edit/')) {
            const id = hash.replace('#/edit/', '');
            if (id) { app.showEdit(id); return; }
        }

        // Ejecuta la ruta correspondiente o vuelve al inicio si no se encuentra.
        const route = this.routes[hash] || this.routes['#/home'];
        route();
    }
};

// --- Application Logic ---
const app = {
    showView(id) {
        dom.getViews().forEach(v => v.classList.add('hidden'));
        const activeView = document.getElementById(`view-${id}`);
        if (activeView) activeView.classList.remove('hidden');
    },

    // V13: Global Modal Handler
    showMessage(title, message, type = 'success') {
        const iconDiv = document.getElementById('status-icon');
        const titleEl = document.getElementById('status-title');
        const msgEl = document.getElementById('status-message');

        titleEl.innerText = title;
        msgEl.innerText = message;

        if (type === 'success') {
            iconDiv.innerHTML = '<i class="bi bi-check-circle-fill text-success" style="font-size: 4rem;"></i>';
            titleEl.className = "fw-bold mb-3 text-success";
        } else if (type === 'error') {
            iconDiv.innerHTML = '<i class="bi bi-exclamation-triangle-fill text-danger" style="font-size: 4rem;"></i>';
            titleEl.className = "fw-bold mb-3 text-danger";
        } else {
            iconDiv.innerHTML = '<i class="bi bi-info-circle-fill text-primary" style="font-size: 4rem;"></i>';
            titleEl.className = "fw-bold mb-3 text-primary";
        }

        new bootstrap.Modal('#statusModal').show();
    },

    // V16: Robust User ID Helper
    // V16: Recupera el ID del usuario actual de forma segura gestionando posibles inconsistencias de nombres (PascalCase vs camelCase).
    getValidUserId() {
        if (!state.currentUser) return null;
        const id = state.currentUser.userId || state.currentUser.UserId;
        return (id && id !== 'undefined') ? id : null;
    },

    /**
     * CARGA DEL FEED (Principal)
     * Propósito: Obtener y mostrar la lista de historias paginada y filtrada.
     * ¿Por qué?: Es el punto de entrada principal donde los usuarios descubren contenido.
     */
    async loadFeed(page = 1) {
        state.currentPage = page;
        this.showView('home');
        window.scrollTo(0, 0); // Vuelve arriba para una mejor experiencia de lectura.

        // Muestra un spinner de carga mientras llegan los datos del servidor.
        dom.postsContainer.innerHTML = '<div class="col-12 text-center py-5"><div class="spinner-border text-gold" style="color:#D4AF37"></div></div>';
        dom.paginationContainer.innerHTML = '';

        try {
            const userId = this.getValidUserId();
            // Construye la URL con parámetros de paginación, usuario (para saber si dio like) y etiquetas.
            const userIdParam = userId ? `&userId=${userId}` : '';
            const tagParam = state.filterTag ? `&tag=${encodeURIComponent(state.filterTag)}` : '';
            const baseUrl = `/api/posts?page=${page}&pageSize=10${userIdParam}${tagParam}`;
            const url = state.searchQuery ? `${baseUrl}&q=${encodeURIComponent(state.searchQuery)}` : baseUrl;

            const data = await api.get(url);

            state.posts = data.items;
            state.totalPages = data.totalPages;

            this.renderPosts();
            this.renderPagination();
        } catch (err) {
            dom.postsContainer.innerHTML = `<div class="alert alert-danger mx-auto">Error al sincronizar historias: ${err.message}</div>`;
        }
    },

    /**
     * RENDERIZADO DE TARJETAS (Feed Cards)
     * Propósito: Transformar los objetos de post en elementos visuales atractivos.
     * ¿Por qué?: Proporciona una vista previa rápida del autor, fecha, etiquetas y popularidad (likes).
     */
    renderPosts() {
        if (state.posts.length === 0) {
            dom.postsContainer.innerHTML = '<div class="col-12 text-center py-5 text-muted">No se encontraron historias.</div>';
            return;
        }

        dom.postsContainer.innerHTML = state.posts.map(p => {
            // V37: Extrae solo el conteo de 'Like' para simplificar la vista previa en el feed.
            const likeCount = (p.reactionCounts && p.reactionCounts['Like']) || 0;
            const hasLiked = p.userReactions && p.userReactions.includes('Like');
            const reactionIcon = hasLiked ? 'bi-hand-thumbs-up-fill text-primary' : 'bi-hand-thumbs-up text-muted';

            return `
            <div class="col-md-6 col-lg-4 animate-fade-in-up">
                <div class="card h-100 shadow-sm border-0 bg-white" style="border-radius: 20px;">
                    <a href="#/post/${p.id}" class="text-decoration-none text-dark h-100 d-flex flex-column">
                        <div class="overflow-hidden" style="height: 220px; border-radius: 20px 20px 0 0;">
                            <img src="${p.coverImageUrl || 'https://images.unsplash.com/photo-1499750310107-5fef28a66643?auto=format&fit=crop&q=80&w=800'}" class="card-img-top h-100 w-100 object-fit-cover" alt="${p.title}">
                        </div>
                        <div class="card-body p-4 flex-grow-1">
                            <div class="d-flex justify-content-between align-items-start mb-3">
                                <div class="d-flex flex-wrap gap-1">
                                    ${p.tags && p.tags.length ? p.tags.map(t => `<span class="badge rounded-pill px-2 py-1" style="background: white; color: var(--primary-blue); font-size: 0.65rem; border: 1px solid var(--primary-blue)">${t.toUpperCase()}</span>`).join('') : '<span class="badge rounded-pill px-2 py-1" style="background: white; color: var(--primary-blue); font-size: 0.65rem; border: 1px solid var(--primary-blue)">HISTORIA</span>'}
                                </div>
                                <div class="post-card-stat"><i class="bi ${reactionIcon}"></i> ${likeCount}</div>
                            </div>
                            <h4 class="card-title mb-2 fw-bold text-primary">${p.title}</h4>
                            <p class="card-text text-muted small mb-0">${p.summary}</p>
                        </div>
                        <div class="card-footer bg-white border-0 px-4 pb-4 pt-0">
                            <div class="d-flex align-items-center opacity-75">
                                ${p.authorAvatarUrl ?
                    `<img src="${p.authorAvatarUrl}" class="rounded-circle me-2 object-fit-cover shadow-sm" style="width: 28px; height: 28px; border: 1px solid #eee;">` :
                    `<div class="bg-primary text-white rounded-circle me-2 d-flex align-items-center justify-content-center fw-bold" style="width: 28px; height: 28px; font-size: 0.75rem;">${p.authorName ? p.authorName[0].toUpperCase() : '?'}</div>`
                }
                                <div class="small fw-bold">${p.authorName}</div>
                                <div class="ms-auto small">${new Date(p.publishedAt).toLocaleDateString()}</div>
                            </div>
                        </div>
                    </a>
                </div>
            </div>`;
        }).join('');
    },

    renderPagination() {
        if (state.totalPages <= 1) {
            dom.paginationContainer.innerHTML = '';
            dom.paginationContainerTop.innerHTML = '';
            return;
        }
        let html = '';
        html += `<li class="page-item ${state.currentPage === 1 ? 'disabled' : ''}">
            <a class="page-link border-0 rounded-circle mx-1 shadow-sm" href="javascript:void(0)" onclick="app.loadFeed(${state.currentPage - 1})"><i class="bi bi-chevron-left"></i></a>
        </li>`;
        for (let i = 1; i <= state.totalPages; i++) {
            html += `<li class="page-item ${state.currentPage === i ? 'active' : ''}">
                <a class="page-link border-0 rounded-circle mx-1 shadow-sm ${state.currentPage === i ? 'bg-primary text-white' : 'bg-white text-dark'}" href="javascript:void(0)" onclick="app.loadFeed(${i})">${i}</a>
            </li>`;
        }
        html += `<li class="page-item ${state.currentPage === state.totalPages ? 'disabled' : ''}">
            <a class="page-link border-0 rounded-circle mx-1 shadow-sm" href="javascript:void(0)" onclick="app.loadFeed(${state.currentPage + 1})"><i class="bi bi-chevron-right"></i></a>
        </li>`;
        dom.paginationContainer.innerHTML = html;
        dom.paginationContainerTop.innerHTML = html;
    },

    /**
     * NAVEGACIÓN POR POST (Detail View)
     * Propósito: Cargar y preparar la vista de lectura para un artículo específico.
     */
    async viewPost(id, shouldScroll = true) {
        this.showView('post');
        if (shouldScroll) window.scrollTo(0, 0);

        dom.detailBody.innerHTML = '<div class="text-center py-5"><div class="spinner-border text-primary"></div></div>';
        try {
            const userId = this.getValidUserId();
            const userIdParam = userId ? `?userId=${userId}` : '';
            // Obtiene el detalle completo (incluyendo comentarios y reacciones del usuario).
            const post = await api.get(`/api/posts/${id}${userIdParam}`);
            state.currentPost = post;
            this.renderPostDetail(post);
        } catch (err) {
            this.showMessage("No disponible", "No se pudo cargar esta historia.", "error");
            location.hash = '#/home';
        }
    },

    renderPostDetail(post) {
        dom.detailTitle.innerText = post.title;

        // V21: Cover Image Handling
        if (post.coverImageUrl) {
            dom.detailCoverImg.src = post.coverImageUrl;
            dom.detailCoverContainer.classList.remove('hidden');
        } else {
            dom.detailCoverContainer.classList.add('hidden');
        }

        const tagHtml = post.tags && post.tags.length ?
            post.tags.map(t => `<span class="badge rounded-pill px-3 py-2 mx-1" style="background: white; color: var(--primary-blue); font-size: 0.75rem; border: 1px solid var(--primary-blue)">${t.toUpperCase()}</span>`).join('') :
            `<span class="badge rounded-pill px-3 py-2" style="background: white; color: var(--primary-blue); font-size: 0.75rem; border: 1px solid var(--primary-blue)">ARTÍCULO</span>`;

        dom.detailTagContainer.innerHTML = tagHtml;

        dom.detailMeta.innerHTML = `
            <div class="d-flex align-items-center justify-content-center">
                ${post.authorAvatarUrl ?
                `<img src="${post.authorAvatarUrl}" class="rounded-circle me-3 object-fit-cover border border-white" style="width: 40px; height: 40px; border-width: 2px !important;">` :
                `<i class="bi bi-person-circle me-2" style="color: var(--accent-gold)"></i>`
            }
                <span class="text-white fw-bold">${post.authorName}</span>
                <span class="mx-3 opacity-50 text-white">|</span>
                <i class="bi bi-calendar3 me-2" style="color: var(--accent-gold)"></i> 
                <span class="text-white">${new Date(post.publishedAt).toLocaleDateString()}</span>
            </div>
        `;
        dom.detailBody.innerText = post.content;
        this.renderReactions(post);

        // V27: Author Actions visibility
        const authorActions = document.getElementById('author-actions');
        if (authorActions) {
            const isAuthor = state.currentUser && state.currentUser.userId === post.authorId;
            authorActions.classList.toggle('hidden', !isAuthor);
            if (isAuthor) {
                document.getElementById('btn-edit-post').onclick = () => this.editPost(post);
                document.getElementById('btn-delete-post').onclick = () => this.deletePost(post.id);
            }
        }

        // V26: Update Bookmark Button
        this.updateBookmarkButton(post.isBookmarked);
        dom.btnBookmarkPost.onclick = () => this.toggleBookmark(post.id);
        dom.commentCountBadge.innerText = post.comments.length;

        dom.commentsList.innerHTML = post.comments.length ? post.comments.map(c => `
            <div class="glass-panel border-0 mb-4 p-4 shadow-sm animate-fade-in">
                <div class="d-flex justify-content-between align-items-center mb-3">
                    <div class="d-flex align-items-center">
                        <div class="bg-primary-subtle p-2 rounded-circle me-3"><i class="bi bi-chat-dots-fill text-primary"></i></div>
                        <div>
                            <div class="fw-bold text-primary">${c.authorName}</div>
                            <div class="text-muted" style="font-size: 0.75rem;">${new Date(c.createdAt).toLocaleDateString()}</div>
                        </div>
                    </div>
                </div>
                <p class="mb-0 lh-lg">${c.content}</p>
            </div>
        `).join('') : '<div class="text-center py-5 opacity-50"><p class="m-0">Aún no hay comentarios.</p></div>';
    },

    /**
     * RENDERIZADO DE REACCIONES (Emociones y Votación)
     * Propósito: Mostrar los iconos de reacción y sus conteos actualizados.
     * ¿Por qué?: Permite al usuario interactuar emocionalmente con el contenido de forma visual e inmediata.
     */
    renderReactions(post) {
        if (!dom.reactionsContainer || !dom.votingContainer) return;

        // V36: Definición de los tipos de reacción soportados.
        // isVote separa Like/Dislike del resto para su ubicación física en el layout.
        const reactionTypes = [
            { type: 'Like', icon: 'bi-hand-thumbs-up', activeIcon: 'bi-hand-thumbs-up-fill', label: 'Me gusta', isVote: true },
            { type: 'Love', icon: 'bi-heart', activeIcon: 'bi-heart-fill', label: 'Me encanta', isVote: false },
            { type: 'Laugh', icon: 'bi-emoji-laughing', activeIcon: 'bi-emoji-laughing-fill', label: 'Jaja', isVote: false },
            { type: 'Sad', icon: 'bi-emoji-frown', activeIcon: 'bi-emoji-frown-fill', label: 'Triste', isVote: false },
            { type: 'Angry', icon: 'bi-emoji-angry', activeIcon: 'bi-emoji-angry-fill', label: 'Enojo', isVote: false },
            { type: 'Dislike', icon: 'bi-hand-thumbs-down', activeIcon: 'bi-hand-thumbs-down-fill', label: 'No me gusta', isVote: true }
        ];

        // Función interna para generar el HTML de cada botón de reacción.
        const generateHtml = (rt) => {
            const count = (post.reactionCounts && post.reactionCounts[rt.type]) || 0;
            const isActive = post.userReactions && post.userReactions.includes(rt.type);
            const activeClass = isActive ? 'active' : '';
            const icon = isActive ? rt.activeIcon : rt.icon;
            const btnClass = rt.isVote ? 'btn-vote' : 'btn-emotion';

            return `
                <div class="reaction-item ${btnClass} reaction-${rt.type.toLowerCase()} ${activeClass}" onclick="app.handleReact('${rt.type}')" title="${rt.label}">
                    <i class="bi ${icon} reaction-icon"></i>
                    <span class="reaction-count">${count}</span>
                </div>
            `;
        };

        // V36: Distribuye las reacciones en dos contenedores distintos (Votación vs Emociones).
        dom.votingContainer.innerHTML = reactionTypes.filter(rt => rt.isVote).map(generateHtml).join('');
        dom.reactionsContainer.innerHTML = reactionTypes.filter(rt => !rt.isVote).map(generateHtml).join('');
    },

    /**
     * ENVÍO DE COMENTARIOS
     * Propósito: Permitir a los usuarios publicar opiniones en las historias.
     * ¿Por qué?: Fomenta la participación de la comunidad y la retroalimentación.
     */
    async handleComment() {
        const userId = this.getValidUserId();
        // Validación: Solo usuarios registrados pueden comentar.
        if (!userId) { new bootstrap.Modal('#loginModal').show(); return; }

        const text = dom.commentInput.value.trim();
        if (!text) return;

        dom.btnSubmitComment.disabled = true; // Previene múltiples envíos accidentales.
        try {
            await api.post('/api/interactions/comment', {
                postId: state.currentPost.id,
                authorId: userId,
                content: text
            });
            dom.commentInput.value = ''; // Limpia el área de texto tras el éxito.
            // Recarga el detalle del post para mostrar el nuevo comentario de inmediato.
            await this.viewPost(state.currentPost.id, false);
        } catch (err) {
            this.showMessage("Error", "Error al publicar el comentario.", "error");
        }
        finally { dom.btnSubmitComment.disabled = false; }
    },

    /**
     * PROCESO DE REACCIÓN (Like/Dislike/Emociones)
     * Propósito: Gestionar el envío de la reacción al servidor y actualizar el estado local.
     * ¿Por qué?: Implementa la lógica de "Toggle" (añadir/quitar) y la exclusividad entre Like y Dislike.
     */
    async handleReact(type) {
        const userId = this.getValidUserId();
        // V16: Si el usuario no está logueado, se le invita a hacerlo mediante el modal de Login.
        if (!userId) {
            new bootstrap.Modal('#loginModal').show();
            return;
        }

        if (!state.currentPost) return;

        try {
            const result = await api.post('/api/interactions/react', {
                userId: userId,
                targetId: state.currentPost.id,
                targetType: 'Post',
                type: type
            });

            if (!state.currentPost.userReactions) state.currentPost.userReactions = [];
            if (!state.currentPost.reactionCounts) state.currentPost.reactionCounts = {};

            if (result.toggled === "Added") {
                // V35: Lógica de exclusividad para Feedback Inmediato.
                // Si el usuario da Like, se quita automáticamente el Dislike (y viceversa) localmente.
                if (type === 'Like' || type === 'Dislike') {
                    const opposite = type === 'Like' ? 'Dislike' : 'Like';
                    const idx = state.currentPost.userReactions.indexOf(opposite);
                    if (idx > -1) {
                        state.currentPost.userReactions.splice(idx, 1);
                        if (state.currentPost.reactionCounts[opposite]) state.currentPost.reactionCounts[opposite]--;
                    }
                }

                state.currentPost.userReactions.push(type);
                state.currentPost.reactionCounts[type] = (state.currentPost.reactionCounts[type] || 0) + 1;
            } else {
                // Si el resultado es "Removed", se elimina la reacción del estado local.
                const idx = state.currentPost.userReactions.indexOf(type);
                if (idx > -1) state.currentPost.userReactions.splice(idx, 1);
                if (state.currentPost.reactionCounts[type]) state.currentPost.reactionCounts[type]--;
            }
            // Refresca solo el área de reacciones para un alto rendimiento.
            this.renderReactions(state.currentPost);
        } catch (err) {
            this.showMessage("Error", "No se pudo procesar tu reacción.", "error");
        }
    },

    /**
     * SISTEMA DE REPORTES (Moderación)
     * Propósito: Permitir que los usuarios denuncien contenido inapropiado.
     * ¿Por qué?: Clave para mantener la seguridad y el cumplimiento de normas de la plataforma.
     */
    async handleReport(e) {
        e.preventDefault();
        const userId = this.getValidUserId();
        if (!userId) { new bootstrap.Modal('#loginModal').show(); return; }
        if (!state.currentPost) return;

        const btn = document.getElementById('btn-submit-report');
        btn.disabled = true;
        try {
            await api.post('/api/moderation/report', {
                reporterId: userId,
                targetId: state.currentPost.id,
                targetType: 'Post',
                reason: dom.reportReason.value,
                details: dom.reportDetails.value
            });
            // Oculta el modal de reporte tras el éxito y limpia el formulario.
            bootstrap.Modal.getInstance(document.getElementById('reportModal')).hide();
            dom.reportForm.reset();
            this.showMessage("Éxito", "Reporte enviado para revisión.");
        } catch (err) {
            this.showMessage("Error de envío", "Error al enviar el reporte.", "error");
        }
        finally { btn.disabled = false; }
    },

    /**
     * BÚSQUEDA Y FILTRADO
     * Propósito: Actualizar el feed basado en una consulta de texto o una etiqueta.
     * ¿Por qué?: Ayuda a los usuarios a encontrar contenido específico rápidamente.
     */
    handleSearch(query) {
        state.searchQuery = query;
        this.loadFeed(1); // Siempre vuelve a la página 1 al buscar.
    },

    handleFilterTag(tag) {
        state.filterTag = tag;
        this.loadFeed(1);
    },

    /**
     * GESTIÓN DE ETIQUETAS (Tags)
     * Propósito: Recuperar y organizar las categorías de contenido.
     * ¿Por qué?: Permite una clasificación dinámica sin depender de etiquetas estáticas en el frontend.
     */
    async fetchTags() {
        if (state.availableTags) return state.availableTags;
        try {
            const tags = await api.get('/api/posts/tags');
            state.availableTags = tags;
            this.populateFilterDropdown(); // Actualiza el selector del navbar al cargar las etiquetas.
            return tags;
        } catch (err) { return []; }
    },

    // Llena el <select> de filtrado en el navbar.
    populateFilterDropdown() {
        if (!dom.filterTagSelect || !state.availableTags) return;
        const currentFilter = state.filterTag || "";
        dom.filterTagSelect.innerHTML = '<option value="">Todas las etiquetas</option>' +
            state.availableTags.map(t => `<option value="${t}" ${t === currentFilter ? 'selected' : ''}>${t}</option>`).join('');
    },

    renderTagCheckboxes(container, selectedTags = []) {
        if (!container || !state.availableTags) return;
        container.innerHTML = state.availableTags.map(t => `
            <div class="form-check form-check-inline m-0">
                <input class="form-check-input hidden-checkbox" type="checkbox" value="${t}" id="tag-${container.id}-${t}" ${selectedTags.includes(t) ? 'checked' : ''}>
                <label class="btn btn-sm rounded-pill px-3 py-1 fw-bold tag-label" for="tag-${container.id}-${t}" style="font-size: 0.75rem;">
                    ${t}
                </label>
            </div>
        `).join('');
    },

    getSelectedTags(container) {
        if (!container) return [];
        return Array.from(container.querySelectorAll('input:checked')).map(cb => cb.value);
    },

    /**
     * CREACIÓN DE HISTORIAS
     * Propósito: Preparar y mostrar el formulario para publicar nuevo contenido.
     * ¿Por qué?: Garantiza que solo usuarios con roles de 'Author', 'Admin' o 'Moderator' puedan crear posts.
     */
    async showCreate() {
        // V28: Verificación de autorización en el cliente para redirección rápida.
        const isAuthorized = state.currentUser?.roles.some(r => r === 'Author' || r === 'Admin' || r === 'Moderator');
        if (!isAuthorized) { location.hash = '#/home'; return; }

        dom.createForm.reset(); // Limpia datos de sesiones previas.
        state.editingPostId = null;
        await this.fetchTags();
        // Renderiza las etiquetas como checkboxes para facilitar la selección múltiple.
        this.renderTagCheckboxes(dom.createTagsContainer);
        this.showView('create');
    },

    async showEdit(id) {
        // V28: Dedicated Edit Page
        const isAuthorized = state.currentUser?.roles.some(r => r === 'Author' || r === 'Admin' || r === 'Moderator');
        if (!isAuthorized) { location.hash = '#/home'; return; }

        this.showView('edit');
        try {
            const post = await api.get(`/api/posts/${id}`);
            state.editingPostId = id;
            dom.editTitleInput.value = post.title;
            dom.editImageInput.value = post.coverImageUrl || "";
            dom.editSummaryInput.value = post.summary || "";
            dom.editBodyInput.value = post.content;

            await this.fetchTags();
            this.renderTagCheckboxes(dom.editTagsContainer, post.tags || []);
        } catch (err) {
            this.showMessage("Error", "No se pudo cargar la historia para editar.", "error");
            location.hash = '#/home';
        }
    },

    async handleUpdatePost(e) {
        e.preventDefault();
        if (!state.editingPostId) return;

        const userId = this.getValidUserId();
        const data = {
            id: state.editingPostId,
            authorId: userId,
            title: dom.editTitleInput.value,
            coverImageUrl: dom.editImageInput.value,
            summary: dom.editSummaryInput.value,
            content: dom.editBodyInput.value,
            tags: this.getSelectedTags(dom.editTagsContainer),
            status: 'Published'
        };

        try {
            await api.put(`/api/posts/${state.editingPostId}`, data);
            this.showMessage("Actualizado", "¡Tu historia ha sido actualizada!");
            state.editingPostId = null;
            location.hash = '#/home';
        } catch (err) {
            this.showMessage("Error", "Error al actualizar la historia.", "error");
        }
    },

    /**
     * PROCESO DE PUBLICACIÓN (Create Post)
     * Propósito: Capturar los datos del formulario y enviarlos al servidor.
     */
    async handleCreatePost(e) {
        e.preventDefault();
        const userId = this.getValidUserId();

        const data = {
            id: "00000000-0000-0000-0000-000000000000", // GUID vacío requerido por el servidor para nuevos registros.
            authorId: userId,
            title: document.getElementById('input-create-title').value,
            coverImageUrl: document.getElementById('input-create-image').value,
            summary: document.getElementById('input-create-summary').value,
            content: document.getElementById('input-create-body').value,
            tags: this.getSelectedTags(dom.createTagsContainer),
            status: 'Published'
        };

        try {
            await api.post('/api/posts', data);
            this.showMessage("Éxito", "¡Tu historia ha sido publicada!");
            dom.createForm.reset();
            location.hash = '#/home'; // Redirige al inicio tras publicar.
        } catch (err) {
            this.showMessage("Error", "Error al procesar la historia.", "error");
        }
    },

    editPost(post) {
        location.hash = `#/edit/${post.id}`;
    },

    /**
     * ELIMINACIÓN DE HISTORIAS
     * Propósito: Borrar contenido de forma segura con confirmación previa.
     * ¿Por qué?: Evita borrados accidentales mediante el uso de modales de confirmación premium.
     */
    deletePost(id) {
        state.pendingDeleteId = id; // Guarda el ID temporalmente para la confirmación.
        new bootstrap.Modal('#deleteConfirmModal').show();
        // Asigna la acción de borrado al botón del modal.
        document.getElementById('btn-delete-post-final').onclick = () => this.processDeletePost();
    },

    async processDeletePost() {
        if (!state.pendingDeleteId) return;
        const id = state.pendingDeleteId;
        const userId = this.getValidUserId();
        const btn = document.getElementById('btn-delete-post-final');
        btn.disabled = true;
        try {
            await fetch(`/api/posts/${id}?userId=${userId}`, { method: 'DELETE' });
            bootstrap.Modal.getInstance(document.getElementById('deleteConfirmModal')).hide();
            this.showMessage("Eliminado", "La historia ha sido borrada.");
            location.hash = '#/home';
        } catch (err) {
            this.showMessage("Error", "No se pudo eliminar la historia.", "error");
        } finally {
            btn.disabled = false;
            state.pendingDeleteId = null;
        }
    },

    /**
     * GESTIÓN DE PERFIL
     * Propósito: Visualizar y actualizar la información personal del usuario.
     * ¿Por qué?: Permite al usuario personalizar su biografía e imagen, y ver sus estadísticas de publicación.
     */
    async showProfile() {
        const userId = this.getValidUserId();
        // Redirige al inicio si no hay sesión o si es un usuario invitado (Guest).
        if (!userId || state.currentUser?.userName === 'Guest') { location.hash = '#/home'; return; }
        this.showView('profile');

        try {
            const profile = await api.get(`/api/users/profile/${userId}`);
            this.renderProfile(profile);
            this.loadBookmarks(userId); // Carga también los marcadores del usuario.
        } catch (err) {
            console.error("Profile load error:", err);
            this.renderProfile();
        }
    },

    /**
     * RENDERIZADO DE MARCADORES (Bookmarks)
     * Propósito: Mostrar la lista de historias guardadas por el usuario.
     * ¿Por qué?: Facilita el acceso rápido a contenido que el usuario consideró valioso.
     */
    renderBookmarks(bookmarks) {
        if (!dom.bookmarksContainer) return;
        if (!bookmarks || bookmarks.length === 0) {
            dom.bookmarksContainer.innerHTML = `
                <div class="col-12 text-center py-5 text-muted opacity-50">
                    <i class="bi bi-journal-bookmark fs-1 d-block mb-3"></i>
                    Aún no has guardado ninguna historia.
                </div>`;
            return;
        }

        dom.bookmarksContainer.innerHTML = bookmarks.map(p => `
            <div class="col-12">
                <a href="#/post/${p.id}" class="text-decoration-none">
                    <div class="card border-0 shadow-sm hover-lift" style="border-radius: 15px; background: #fff;">
                        <div class="card-body p-3 d-flex align-items-center">
                            <img src="${p.coverImageUrl || 'https://images.unsplash.com/photo-1499750310107-5fef28a66643?auto=format&fit=crop&q=80&w=200'}" 
                                 class="rounded-3 me-3 object-fit-cover" style="width: 60px; height: 60px;">
                            <div>
                                <h6 class="fw-bold mb-1 text-primary text-truncate" style="max-width: 250px;">${p.title}</h6>
                                <div class="text-muted small">Por ${p.authorName}</div>
                            </div>
                            <div class="ms-auto">
                                <i class="bi bi-chevron-right text-muted"></i>
                            </div>
                        </div>
                    </div>
                </a>
            </div>
        `).join('');
    },

    /**
     * RENDERIZADO DE PERFIL
     * Propósito: Población de datos del perfil en la UI (Nombre, Bio, Avatar).
     */
    renderProfile(apiData = null) {
        document.getElementById('profile-view-name').innerText = state.currentUser.userName;
        document.getElementById('profile-view-email').innerText = state.currentUser.email || "";
        const bioView = document.getElementById('profile-view-bio');
        if (bioView) bioView.innerText = apiData ? apiData.bio : (state.currentUser.bio || "Entusiasta de YapBlog");

        // V25: Gestión dinámica del Avatar (Imagen personalizada vs Iniciales).
        const avatarEl = document.getElementById('profile-view-avatar');
        const finalAvatarUrl = (apiData && apiData.avatarUrl) || state.currentUser.avatarUrl;

        if (finalAvatarUrl) {
            avatarEl.innerText = '';
            avatarEl.style.backgroundImage = `url("${finalAvatarUrl}")`;
            avatarEl.style.backgroundSize = 'cover';
            avatarEl.style.backgroundPosition = 'center';
            dom.profileAvatarInput.value = finalAvatarUrl;
        } else {
            avatarEl.innerText = state.currentUser.userName ? state.currentUser.userName[0].toUpperCase() : '?';
            avatarEl.style.backgroundImage = 'none';
            dom.profileAvatarInput.value = "";
        }

        dom.profileNameInput.value = state.currentUser.userName;
        dom.profileEmailInput.value = state.currentUser.email || "";
        if (dom.profileBioInput) dom.profileBioInput.value = apiData ? apiData.bio : (state.currentUser.bio || "");

        // V17: Contador de historias escritas por el autor.
        if (document.getElementById('profile-stat-posts')) {
            document.getElementById('profile-stat-posts').innerText = apiData ? apiData.postCount : "0";
        }

        // V23: Visibilidad condicional del acceso Admin según roles.
        const adminSection = document.getElementById('profile-admin-section');
        if (adminSection) {
            adminSection.style.display = (state.currentUser.roles.includes('Admin') || state.currentUser.roles.includes('Moderator')) ? 'block' : 'none';
        }
    },

    /**
     * ACTUALIZACIÓN DE PERFIL (Save)
     * Propósito: Guardar los cambios realizados en el modal de edición de perfil.
     */
    async handleSaveProfile() {
        const userId = this.getValidUserId();
        const data = {
            displayName: dom.profileNameInput.value.trim(),
            email: dom.profileEmailInput.value.trim(),
            bio: dom.profileBioInput ? dom.profileBioInput.value.trim() : "Entusiasta de YapBlog",
            avatarUrl: dom.profileAvatarInput.value.trim()
        };
        if (!data.displayName || !userId) return;
        dom.btnSaveProfile.disabled = true;
        try {
            await api.put(`/api/users/profile/${userId}`, data);

            // Sincroniza los cambios con el estado global y localStorage.
            state.currentUser.userName = data.displayName;
            state.currentUser.email = data.email;
            state.currentUser.bio = data.bio;
            state.currentUser.avatarUrl = data.avatarUrl;
            localStorage.setItem('yapUser', JSON.stringify(state.currentUser));

            const modalEl = document.getElementById('editProfileModal');
            const modal = bootstrap.Modal.getInstance(modalEl);
            if (modal) modal.hide();

            this.showProfile();
            this.updateAuthUI();
            this.showMessage("¡Sincronizado!", "Tu identidad visual ha sido actualizada.");
        } catch (err) {
            this.showMessage("Error", "No se pudo actualizar el perfil.", "error");
        }
        finally { dom.btnSaveProfile.disabled = false; }
    },

    async toggleBookmark(postId) {
        const userId = this.getValidUserId();
        if (!userId || state.currentUser?.userName === 'Guest') {
            this.showMessage("Acceso Requerido", "Inicia sesión para guardar historias.", "error");
            return;
        }

        try {
            const result = await api.post('/api/bookmarks', { userId, postId });
            const isBookmarked = result.toggled === "Added";
            this.updateBookmarkButton(isBookmarked);
            if (isBookmarked) {
                this.showMessage("Marcador Añadido", "Historia guardada en tu perfil.");
            }
        } catch (err) {
            this.showMessage("Error", "No se pudo actualizar el marcador.", "error");
        }
    },

    updateBookmarkButton(isBookmarked) {
        if (!dom.btnBookmarkPost) return;
        const icon = document.getElementById('bookmark-icon');
        const text = document.getElementById('bookmark-text');

        if (isBookmarked) {
            dom.btnBookmarkPost.classList.replace('btn-outline-warning', 'btn-warning');
            icon.className = "bi bi-bookmark-fill me-2";
            text.innerText = "Guardado";
        } else {
            dom.btnBookmarkPost.classList.replace('btn-warning', 'btn-outline-warning');
            icon.className = "bi bi-bookmark me-2";
            text.innerText = "Guardar";
        }
    },

    /**
     * PANEL DE ADMINISTRACIÓN
     * Propósito: Gestionar la salud de la comunidad mediante la revisión de reportes.
     */
    async showAdmin() {
        // Doble verificación: Si el usuario no es Admin, es expulsado de vuelta al feed.
        if (!state.currentUser?.roles.includes('Admin')) { location.hash = '#/home'; return; }
        this.showView('admin');
        await app.loadReports();
    },

    /**
     * CARGA DE REPORTES (Admin)
     * Propósito: Obtener la lista de denuncias activas desde el servidor.
     */
    async loadReports() {
        dom.adminReportsList.innerHTML = '<tr><td colspan="7" class="text-center py-5"><div class="spinner-border text-primary"></div></td></tr>';
        try {
            state.reports = await api.get('/api/moderation/reports');
            this.renderReports();
        } catch (err) {
            dom.adminReportsList.innerHTML = '<tr><td colspan="7" class="text-center text-danger py-4">Error al cargar los reportes.</td></tr>';
        }
    },

    /**
     * RENDERIZADO DE TABLA DE REPORTES
     * Propósito: Mostrar los detalles de cada reporte en una tabla legible.
     * ¿Por qué?: Facilita la toma de decisiones rápida al moderador.
     */
    renderReports() {
        if (state.reports.length === 0) {
            dom.adminReportsList.innerHTML = '<tr><td colspan="7" class="text-center py-5 text-muted">No community reports found.</td></tr>';
            return;
        }
        dom.adminReportsList.innerHTML = state.reports.map(r => `
            <tr>
                <td class="px-3 small text-muted">${new Date(r.createdAt).toLocaleDateString()}</td>
                <td class="px-3">
                    <div class="fw-bold text-primary">${r.targetType}: ${r.targetId.substring(0, 8)}...</div>
                    <a href="#/post/${r.targetId}" class="small text-decoration-none gold-text fw-bold"><i class="bi bi-box-arrow-up-right me-1"></i>Ver Contenido</a>
                </td>
                <td class="px-3"><span class="badge bg-light text-dark shadow-sm border">${this.translateReason(r.reason)}</span></td>
                <td class="px-3 small text-muted">${r.reporterId.substring(0, 8)}...</td>
                <td class="px-3"><span class="badge ${this.getReportStatusColor(r.status)}">${this.translateStatus(r.status)}</span></td>
                <td class="px-3 text-end">
                    <button class="btn btn-sm btn-light p-1 me-2" title="Ver Detalles" onclick="app.showReportDetail('${r.id}')"><i class="bi bi-eye-fill text-primary"></i></button>
                    ${r.status === 'Open' ? `
                        <button class="btn btn-sm btn-outline-danger rounded-pill px-3 me-2" onclick="app.confirmModeration('${r.id}', 'HideContent')">Retirar</button>
                        <button class="btn btn-sm btn-outline-secondary rounded-pill px-3" onclick="app.confirmModeration('${r.id}', 'NoAction')">Ignorar</button>
                    ` : '<span class="text-muted small">Procesado</span>'}
                </td>
            </tr>
        `).join('');
    },

    translateReason(reason) {
        const reasons = {
            'Spam': 'Correo No Deseado',
            'Harassment': 'Acoso',
            'Hate': 'Discurso de Odio',
            'Violence': 'Violencia',
            'NSFW': 'Inapropiado / NSFW',
            'Other': 'Otro'
        };
        return reasons[reason] || reason;
    },

    translateStatus(status) {
        const statuses = {
            'Open': 'Abierto',
            'Actioned': 'Atendido',
            'Rejected': 'Rechazado'
        };
        return statuses[status] || status;
    },

    getReportStatusColor(status) {
        switch (status) {
            case 'Open': return 'bg-warning-subtle text-warning border border-warning';
            case 'Actioned': return 'bg-success-subtle text-success border border-success';
            case 'Rejected': return 'bg-light text-muted border';
            default: return 'bg-light text-dark';
        }
    },

    showReportDetail(id) {
        const report = state.reports.find(r => r.id === id);
        if (!report) return;
        document.getElementById('report-detail-target-id').innerText = report.targetId;
        document.getElementById('report-detail-reason').innerText = report.reason;
        document.getElementById('report-detail-comments').innerText = report.details || "No se proporcionaron comentarios.";
        new bootstrap.Modal('#reportDetailModal').show();
    },

    confirmModeration(reportId, decision) {
        state.pendingAction = { reportId, decision };
        const title = document.getElementById('mod-confirm-title');
        const text = document.getElementById('mod-confirm-text');
        const icon = document.getElementById('mod-confirm-icon');
        if (decision === 'HideContent') {
            title.innerText = "Confirmar Retirada de Contenido";
            text.innerText = "Esta acción ocultará la publicación reportada de todos los feeds públicos.";
            icon.innerHTML = '<i class="bi bi-trash-fill text-danger display-4"></i>';
        } else {
            title.innerText = "Ignorar Reporte";
            text.innerText = "Este reporte se marcará como rechazado.";
            icon.innerHTML = '<i class="bi bi-slash-circle text-secondary display-4"></i>';
        }
        new bootstrap.Modal('#moderationConfirmModal').show();
    },

    /**
     * PROCESADO DE MODERACIÓN
     * Propósito: Ejecutar la decisión tomada sobre un reporte.
     * ¿Por qué?: Comunica al servidor si el contenido debe ser retirado o si el reporte fue desestimado.
     */
    async processModeration() {
        if (!state.pendingAction) return;
        const { reportId, decision } = state.pendingAction;
        try {
            await api.post('/api/moderation/action', {
                reportId: reportId,
                decision: decision,
                notes: 'Procesado vía Portal Admin v19'
            });
            bootstrap.Modal.getInstance(document.getElementById('moderationConfirmModal')).hide();
            this.showMessage("Moderación Completada", "Estado del contenido actualizado correctamente.");
            await this.loadReports(); // Recarga la lista para reflejar el cambio de estado.
        } catch (err) {
            this.showMessage("Moderación Fallida", "La acción no pudo ser completada.", "error");
        }
        finally { state.pendingAction = null; }
    },

    // --- Authentication & Notifications ---
    /**
     * SISTEMA DE AUTENTICACIÓN
     * Propósito: Gestionar el acceso de usuarios registrados.
     * ¿Por qué?: Permite identificar autores y moderadores para habilitar funciones protegidas.
     */
    async login(email) {
        try {
            const user = await api.post('/api/auth/login', { email, password: 'password' });
            // Construye el objeto de sesión para el estado y localStorage.
            const currentUser = {
                userId: user.userId || user.UserId,
                userName: user.userName || user.UserName,
                roles: user.roles || user.Roles,
                email: email
            };
            state.currentUser = currentUser;
            localStorage.setItem('yapUser', JSON.stringify(state.currentUser));

            // V24: Redirige y limpia la memoria caché del navegador para cargar el nuevo estado.
            location.href = '#/home';
            location.reload();
        } catch (err) {
            this.showMessage("Acceso Denegado", "Credenciales inválidas proporcionadas.", "error");
        }
    },

    /**
     * SESIÓN AUTOMÁTICA DE INVITADO
     * Propósito: Asegurar que todo visitante tenga un ID de usuario, incluso sin loguearse.
     * ¿Por qué?: Permite al backend rastrear reacciones y lecturas sin obligar al registro inmediato.
     */
    async initGuest() {
        const stored = localStorage.getItem('yapUser');
        if (stored) return; // Respeta la sesión si ya existe (ej. Anibal, Luis).

        try {
            const guest = await api.post('/api/auth/login', { email: 'guest@yapblog.com', password: 'password' });
            const currentUser = {
                userId: guest.userId || guest.UserId,
                userName: guest.userName || guest.UserName,
                roles: guest.roles || guest.Roles,
                email: 'guest@yapblog.com'
            };
            state.currentUser = currentUser;
            localStorage.setItem('yapUser', JSON.stringify(state.currentUser));
            this.updateAuthUI();
        } catch (err) { console.warn("Guest auto-login skipped."); }
    },

    logout() {
        state.currentUser = null;
        localStorage.removeItem('yapUser');
        location.href = '#/home';
        location.reload();
    },

    /**
     * ACTUALIZACIÓN DE INTERFAZ POR AUTENTICACIÓN
     * Propósito: Modificar el Navbar y los permisos de vista según el usuario actual.
     * ¿Por qué?: Protege el acceso visual a áreas restringidas (Admin/Create) para usuarios sin rol.
     */
    updateAuthUI() {
        const isGuest = !state.currentUser || state.currentUser.userName === 'Guest';

        if (isGuest) {
            // UI para usuarios no identificados (Muestra botón de login).
            dom.authSection.innerHTML = `
                <div class="d-flex align-items-center gap-3">
                    <div class="d-flex align-items-center opacity-75">
                         <div class="bg-secondary text-white rounded-circle me-2 d-flex align-items-center justify-content-center fw-bold" style="width: 28px; height: 28px; font-size: 0.8rem;">I</div>
                         <span class="fw-bold small text-muted">Navegando como Invitado</span>
                    </div>
                    <button class="btn btn-primary rounded-pill px-4 fw-bold shadow-sm" data-bs-toggle="modal" data-bs-target="#loginModal">Iniciar Sesión</button>
                </div>`;
            dom.navItemCreate.style.display = 'none';
            dom.navItemAdmin.style.display = 'none';
        } else {
            // UI para usuarios logueados (Muestra Avatar y Dropdown de cuenta).
            const initial = state.currentUser.userName ? state.currentUser.userName[0].toUpperCase() : '?';
            const avatarHtml = state.currentUser.avatarUrl ?
                `<img src="${state.currentUser.avatarUrl}" class="rounded-circle me-2 object-fit-cover shadow-sm" style="width: 28px; height: 28px; border: 1px solid #eee;">` :
                `<div class="bg-primary text-white rounded-circle me-2 d-flex align-items-center justify-content-center fw-bold" style="width: 28px; height: 28px; font-size: 0.8rem;">${initial}</div>`;

            dom.authSection.innerHTML = `
                <div class="dropdown">
                    <button class="btn btn-light rounded-pill dropdown-toggle d-flex align-items-center px-3 border shadow-sm" type="button" data-bs-toggle="dropdown">
                        ${avatarHtml}
                        <span class="fw-bold small">${state.currentUser.userName}</span>
                    </button>
                    <ul class="dropdown-menu dropdown-menu-end shadow border-0 mt-3 p-2" style="border-radius:12px;">
                        <li><a class="dropdown-item py-2 px-3 rounded-2" href="#/profile"><i class="bi bi-person me-2"></i> Perfil</a></li>
                        <li><hr class="dropdown-divider opacity-10"></li>
                        <li><a class="dropdown-item py-2 px-3 rounded-2 text-danger fw-bold" href="#" onclick="app.logout()"><i class="bi bi-box-arrow-right me-2"></i> Cerrar Sesión</a></li>
                    </ul>
                </div>`;
            // Habilita botones específicos si los roles coinciden.
            if (state.currentUser.roles.includes('Author') || state.currentUser.roles.includes('Admin')) dom.navItemCreate.style.display = 'block';
            if (state.currentUser.roles.includes('Admin') || state.currentUser.roles.includes('Moderator')) dom.navItemAdmin.style.display = 'block';
        }
    },

    async loadNotifications() {
        const userId = this.getValidUserId();
        if (!userId || state.currentUser?.userName === 'Guest') return;
        try {
            const notifs = await api.get(`/api/notifications?userId=${userId}`);
            this.renderNotifications(notifs);
        } catch (err) { }
    },

    renderNotifications(notifs) {
        if (notifs.length > 0) {
            dom.notifBadge.innerText = notifs.length;
            dom.notifBadge.classList.remove('hidden');
            dom.notifEmpty.classList.add('hidden');
            dom.notifItems.innerHTML = notifs.map(n => `
                <li class="border-bottom p-3">
                    <div class="d-flex justify-content-between align-items-start mb-1">
                        <a class="text-decoration-none" href="${n.linkUrl || '#'}" onclick="app.markRead('${n.id}')">
                            <div class="fw-bold text-primary small">${n.title}</div>
                        </a>
                        <button class="btn btn-sm text-muted p-0 ms-2" title="Marcar como leído" onclick="event.stopPropagation(); app.markRead('${n.id}', true)">
                            <i class="bi bi-check2-circle fs-5"></i>
                        </button>
                    </div>
                    <div class="text-muted" style="font-size: 0.8rem;">${n.message}</div>
                </li>`).join('');
        } else {
            dom.notifBadge.classList.add('hidden');
            dom.notifEmpty.classList.remove('hidden');
            dom.notifItems.innerHTML = '';
        }
    },

    async markRead(id, silent = false) {
        try {
            await api.post(`/api/notifications/${id}/read`);
            this.loadNotifications();
        } catch (err) { }
    }
};

window.app = app;

document.addEventListener('DOMContentLoaded', async () => {
    await app.initGuest();
    await app.fetchTags(); // New: Populate tags on startup
    router.init();
    app.updateAuthUI();
    if (state.currentUser) app.loadNotifications();

    if (dom.btnOpenReport) {
        dom.btnOpenReport.onclick = () => {
            const userId = app.getValidUserId();
            if (!userId) {
                new bootstrap.Modal('#loginModal').show();
                return;
            }
            new bootstrap.Modal('#reportModal').show();
        };
    }

    dom.btnSubmitComment.onclick = () => app.handleComment();
    dom.reportForm.onsubmit = (e) => app.handleReport(e);
    if (dom.createForm) dom.createForm.onsubmit = (e) => app.handleCreatePost(e);
    if (dom.editForm) dom.editForm.onsubmit = (e) => app.handleUpdatePost(e);
    dom.btnSaveProfile.onclick = () => app.handleSaveProfile();
    document.getElementById('btn-mod-confirm-yes').onclick = () => app.processModeration();

    let searchTimeout;
    dom.searchInput.oninput = (e) => {
        clearTimeout(searchTimeout);
        searchTimeout = setTimeout(() => app.handleSearch(e.target.value), 400);
    };

    if (dom.filterTagSelect) {
        dom.filterTagSelect.onchange = (e) => app.handleFilterTag(e.target.value);
    }
});
