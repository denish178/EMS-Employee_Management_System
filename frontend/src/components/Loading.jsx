function Loading({ message = 'Loading...' }) {
  return (
    <div className="d-flex justify-content-center align-items-center py-5">
      <div className="spinner-border text-primary" role="status">
        <span className="visually-hidden">{message}</span>
      </div>
      <span className="ms-2 text-muted">{message}</span>
    </div>
  );
}

export default Loading;
